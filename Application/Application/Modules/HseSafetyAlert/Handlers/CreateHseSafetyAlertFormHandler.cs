using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.HseSafetyAlert;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.HseSafetyAlert.Commands;
using AutoMapper;
using Entities.Models.HseSafetyAlert;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.HseSafetyAlert.Handlers
{
    public class CreateHseSafetyAlertFormCommandHandler : IRequestHandler<CreateHseSafetyAlertFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IHseSafetyAlert _context;
        private readonly HseSafetyAlertRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HseSafetyAlertActions _hsesafetyalertActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateHseSafetyAlertFormCommandHandler(
            IHseSafetyAlert context, HseSafetyAlertRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,HseSafetyAlertActions hsesafetyalertActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
        {
            _context = context;
            _rule = rule;
            _mapper = mapper;
            _mailService = mailService;
             _mailMethodService = mailMethodService;
            _env = env;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _reportsService = reportsService;
            _hsesafetyalertActions = hsesafetyalertActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateHseSafetyAlertFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.hsesafetyalert?? throw new ArgumentNullException(nameof(request.hsesafetyalert));
            var hsesafetyalert = _mapper.Map<HseSafetyAlertModel>(dto);

            await _hsesafetyalertActions.ExecuteAllActionsAsync(hsesafetyalert, "HseSafetyAlertForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(hsesafetyalert, "HseSafetyAlertForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(hsesafetyalert.Alertcode) && hsesafetyalert.Alertcode.Length > 30)
                throw new InvalidOperationException("Alert Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(hsesafetyalert.Alerttitle) && hsesafetyalert.Alerttitle.Length > 200)
                throw new InvalidOperationException("Alert Headline length exceeded. Maximum allowed is 200 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(hsesafetyalert, "HseSafetyAlert", 1021);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateHseSafetyAlertForm(hsesafetyalert);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            hsesafetyalert.ID = result.Id;

            // Save HseSafetyAlert_TargetBusinessUnits mapping table
            if (!string.IsNullOrWhiteSpace(hsesafetyalert.Targetbusinessunits_BusinessUnitIds))
            {

                var targetbusinessunitsMappings = hsesafetyalert.Targetbusinessunits_BusinessUnitIds
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => new HseSafetyAlert_TargetBusinessUnitsModel
                    {
                        HseSafetyAlertID = hsesafetyalert.ID,
                        BusinessUnitID = Int32.Parse(id)
                    }).ToList();

                if (targetbusinessunitsMappings.Any())
                    await _context.SaveHseSafetyAlert_TargetBusinessUnitsMappings(targetbusinessunitsMappings);
            }

            List<string> reportNames = await _hsesafetyalertActions.ExecuteAllActionsAsync(hsesafetyalert, "HseSafetyAlertForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1021, "HseSafetyAlert", result.Id.ToString()!, hsesafetyalert.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("HseSafetyAlert", result.Id.ToString()!, hsesafetyalert, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
