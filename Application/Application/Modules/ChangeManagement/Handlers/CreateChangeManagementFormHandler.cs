using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ChangeManagement;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ChangeManagement.Commands;
using AutoMapper;
using Entities.Models.ChangeManagement;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ChangeManagement.Handlers
{
    public class CreateChangeManagementFormCommandHandler : IRequestHandler<CreateChangeManagementFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IChangeManagement _context;
        private readonly ChangeManagementRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ChangeManagementActions _changemanagementActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateChangeManagementFormCommandHandler(
            IChangeManagement context, ChangeManagementRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ChangeManagementActions changemanagementActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _changemanagementActions = changemanagementActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateChangeManagementFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.changemanagement?? throw new ArgumentNullException(nameof(request.changemanagement));
            var changemanagement = _mapper.Map<ChangeManagementModel>(dto);

            if (!string.IsNullOrEmpty(changemanagement.AuthorizerSignOffBase64))
            {
                try
                {
                    var base64 = changemanagement.AuthorizerSignOffBase64.Contains(",") ? changemanagement.AuthorizerSignOffBase64.Split(',')[1] : changemanagement.AuthorizerSignOffBase64;
                    changemanagement.AuthorizerSignOff = Convert.FromBase64String(base64);
                }
                catch (Exception ex)
                {
                    var failSig = ex.Message;
                }
            }

            await _changemanagementActions.ExecuteAllActionsAsync(changemanagement, "ChangeManagementForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(changemanagement, "ChangeManagementForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(changemanagement.Mocnumber) && changemanagement.Mocnumber.Length > 30)
                throw new InvalidOperationException("MOC Number length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(changemanagement.Mocvariant) && changemanagement.Mocvariant.Length > 30)
                throw new InvalidOperationException("Change Type (MOC / MOCMB) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(changemanagement.Changetitle) && changemanagement.Changetitle.Length > 200)
                throw new InvalidOperationException("Description of Change length exceeded. Maximum allowed is 200 characters.");
            if (!string.IsNullOrWhiteSpace(changemanagement.Mocstatus) && changemanagement.Mocstatus.Length > 40)
                throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(changemanagement, "ChangeManagement", 1027);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateChangeManagementForm(changemanagement);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            changemanagement.ID = result.Id;

            // Save ChangeManagement_AffectedAreas mapping table
            if (!string.IsNullOrWhiteSpace(changemanagement.Affectedareas_WorkLocationIds))
            {

                var affectedareasMappings = changemanagement.Affectedareas_WorkLocationIds
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => new ChangeManagement_AffectedAreasModel
                    {
                        ChangeManagementID = changemanagement.ID,
                        WorkLocationID = Int32.Parse(id)
                    }).ToList();

                if (affectedareasMappings.Any())
                    await _context.SaveChangeManagement_AffectedAreasMappings(affectedareasMappings);
            }

            List<string> reportNames = await _changemanagementActions.ExecuteAllActionsAsync(changemanagement, "ChangeManagementForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1027, "ChangeManagement", result.Id.ToString()!, changemanagement.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ChangeManagement", result.Id.ToString()!, changemanagement, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
