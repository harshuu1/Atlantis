using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ComplianceExecution;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ComplianceExecution;
using Application.Modules.ComplianceExecution.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ComplianceExecution.Handlers
{
    public class UpdateComplianceExecutionFormCommandHandler : IRequestHandler<UpdateComplianceExecutionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IComplianceExecution _context;
        private readonly ComplianceExecutionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ComplianceExecutionActions _complianceexecutionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateComplianceExecutionFormCommandHandler(
            IComplianceExecution context, ComplianceExecutionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ComplianceExecutionActions complianceexecutionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _complianceexecutionActions = complianceexecutionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateComplianceExecutionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.complianceexecution?? throw new ArgumentNullException(nameof(request.complianceexecution));
            var complianceexecution = _mapper.Map<ComplianceExecutionModel>(dto);

            if (!string.IsNullOrEmpty(complianceexecution.AuditorSignatureBase64))
            {
                try
                {
                    var base64 = complianceexecution.AuditorSignatureBase64.Contains(",") ? complianceexecution.AuditorSignatureBase64.Split(',')[1] : complianceexecution.AuditorSignatureBase64;
                    complianceexecution.AuditorSignature = Convert.FromBase64String(base64);
                }
                catch (Exception ex)
                {
                    var failSig = ex.Message;
                }
            }
                if (complianceexecution.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ComplianceExecution", complianceexecution.ID.ToString()!);

            await _complianceexecutionActions.ExecuteAllActionsAsync(complianceexecution, "ComplianceExecutionForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(complianceexecution, "ComplianceExecutionForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (complianceexecution.Compliancepercent > 9999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Compliance Score (%).");
            if (!string.IsNullOrWhiteSpace(complianceexecution.Executioncode) && complianceexecution.Executioncode.Length > 30) throw new InvalidOperationException("Audit / Inspection No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(complianceexecution.Executionstatus) && complianceexecution.Executionstatus.Length > 40) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetComplianceExecutionById(complianceexecution.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(complianceexecution, existingForPerms, "ComplianceExecution", 1025);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(complianceexecution, "CompliancePercent", "ROUND((QuestionsCompliant * 100.0) / MAX(1, QuestionsChecked), 2)", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateComplianceExecutionForm(complianceexecution);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _complianceexecutionActions.ExecuteAllActionsAsync(complianceexecution, "ComplianceExecutionForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ComplianceExecution", result.Id.ToString()!, existingForPerms, complianceexecution, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
