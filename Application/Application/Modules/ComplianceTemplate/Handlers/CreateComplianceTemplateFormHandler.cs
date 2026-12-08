using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ComplianceTemplate;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ComplianceTemplate.Commands;
using AutoMapper;
using Entities.Models.ComplianceTemplate;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ComplianceTemplate.Handlers
{
    public class CreateComplianceTemplateFormCommandHandler : IRequestHandler<CreateComplianceTemplateFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IComplianceTemplate _context;
        private readonly ComplianceTemplateRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ComplianceTemplateActions _compliancetemplateActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateComplianceTemplateFormCommandHandler(
            IComplianceTemplate context, ComplianceTemplateRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ComplianceTemplateActions compliancetemplateActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _compliancetemplateActions = compliancetemplateActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateComplianceTemplateFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.compliancetemplate?? throw new ArgumentNullException(nameof(request.compliancetemplate));
            var compliancetemplate = _mapper.Map<ComplianceTemplateModel>(dto);

            await _compliancetemplateActions.ExecuteAllActionsAsync(compliancetemplate, "ComplianceTemplateForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(compliancetemplate, "ComplianceTemplateForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (compliancetemplate.Passthresholdpct > 999.99m)
                throw new InvalidOperationException("Please enter a valid allowed range for Pass Threshold (%).");
            if (!string.IsNullOrWhiteSpace(compliancetemplate.Templatecode) && compliancetemplate.Templatecode.Length > 25)
                throw new InvalidOperationException("Template Code length exceeded. Maximum allowed is 25 characters.");
            if (!string.IsNullOrWhiteSpace(compliancetemplate.Templatetitle) && compliancetemplate.Templatetitle.Length > 180)
                throw new InvalidOperationException("Checklist Title length exceeded. Maximum allowed is 180 characters.");
            if (!string.IsNullOrWhiteSpace(compliancetemplate.Templatedomain) && compliancetemplate.Templatedomain.Length > 40)
                throw new InvalidOperationException("Domain (Audit / Inspection) length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(compliancetemplate, "ComplianceTemplate", 1024);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateComplianceTemplateForm(compliancetemplate);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            compliancetemplate.ID = result.Id;

            List<string> reportNames = await _compliancetemplateActions.ExecuteAllActionsAsync(compliancetemplate, "ComplianceTemplateForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1024, "ComplianceTemplate", result.Id.ToString()!, compliancetemplate.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ComplianceTemplate", result.Id.ToString()!, compliancetemplate, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
