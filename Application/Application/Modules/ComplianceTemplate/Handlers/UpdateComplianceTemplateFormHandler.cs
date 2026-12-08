using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ComplianceTemplate;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ComplianceTemplate;
using Application.Modules.ComplianceTemplate.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ComplianceTemplate.Handlers
{
    public class UpdateComplianceTemplateFormCommandHandler : IRequestHandler<UpdateComplianceTemplateFormCommand, CreationResponseModel<Int32>>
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

        public UpdateComplianceTemplateFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateComplianceTemplateFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.compliancetemplate?? throw new ArgumentNullException(nameof(request.compliancetemplate));
            var compliancetemplate = _mapper.Map<ComplianceTemplateModel>(dto);
                if (compliancetemplate.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ComplianceTemplate", compliancetemplate.ID.ToString()!);

            await _compliancetemplateActions.ExecuteAllActionsAsync(compliancetemplate, "ComplianceTemplateForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(compliancetemplate, "ComplianceTemplateForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (compliancetemplate.Passthresholdpct > 999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Pass Threshold (%).");
            if (!string.IsNullOrWhiteSpace(compliancetemplate.Templatecode) && compliancetemplate.Templatecode.Length > 25) throw new InvalidOperationException("Template Code length exceeded. Maximum allowed is 25 characters.");
            if (!string.IsNullOrWhiteSpace(compliancetemplate.Templatetitle) && compliancetemplate.Templatetitle.Length > 180) throw new InvalidOperationException("Checklist Title length exceeded. Maximum allowed is 180 characters.");
            if (!string.IsNullOrWhiteSpace(compliancetemplate.Templatedomain) && compliancetemplate.Templatedomain.Length > 40) throw new InvalidOperationException("Domain (Audit / Inspection) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetComplianceTemplateById(compliancetemplate.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(compliancetemplate, existingForPerms, "ComplianceTemplate", 1024);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateComplianceTemplateForm(compliancetemplate);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _compliancetemplateActions.ExecuteAllActionsAsync(compliancetemplate, "ComplianceTemplateForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ComplianceTemplate", result.Id.ToString()!, existingForPerms, compliancetemplate, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
