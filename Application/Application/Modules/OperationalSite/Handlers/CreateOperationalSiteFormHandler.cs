using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.OperationalSite;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.OperationalSite.Commands;
using AutoMapper;
using Entities.Models.OperationalSite;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.OperationalSite.Handlers
{
    public class CreateOperationalSiteFormCommandHandler : IRequestHandler<CreateOperationalSiteFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IOperationalSite _context;
        private readonly OperationalSiteRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly OperationalSiteActions _operationalsiteActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateOperationalSiteFormCommandHandler(
            IOperationalSite context, OperationalSiteRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,OperationalSiteActions operationalsiteActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _operationalsiteActions = operationalsiteActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateOperationalSiteFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.operationalsite?? throw new ArgumentNullException(nameof(request.operationalsite));
            var operationalsite = _mapper.Map<OperationalSiteModel>(dto);

            await _operationalsiteActions.ExecuteAllActionsAsync(operationalsite, "OperationalSiteForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(operationalsite, "OperationalSiteForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(operationalsite.Sitecode) && operationalsite.Sitecode.Length > 20)
                throw new InvalidOperationException("Site / Rig Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(operationalsite.Sitename) && operationalsite.Sitename.Length > 120)
                throw new InvalidOperationException("Site / Rig / Vessel Name length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(operationalsite.Sitetype) && operationalsite.Sitetype.Length > 50)
                throw new InvalidOperationException("Site Type length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(operationalsite.Geocoordinates) && operationalsite.Geocoordinates.Length > 80)
                throw new InvalidOperationException("Coordinates length exceeded. Maximum allowed is 80 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(operationalsite, "OperationalSite", 1004);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateOperationalSiteForm(operationalsite);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            operationalsite.ID = result.Id;

            List<string> reportNames = await _operationalsiteActions.ExecuteAllActionsAsync(operationalsite, "OperationalSiteForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1004, "OperationalSite", result.Id.ToString()!, operationalsite.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("OperationalSite", result.Id.ToString()!, operationalsite, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
