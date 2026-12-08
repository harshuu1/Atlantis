using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.RiskAssessment;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.RiskAssessment;
using Application.Modules.RiskAssessment.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.RiskAssessment.Handlers
{
    public class UpdateRiskAssessmentFormCommandHandler : IRequestHandler<UpdateRiskAssessmentFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IRiskAssessment _context;
        private readonly RiskAssessmentRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly RiskAssessmentActions _riskassessmentActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateRiskAssessmentFormCommandHandler(
            IRiskAssessment context, RiskAssessmentRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,RiskAssessmentActions riskassessmentActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _riskassessmentActions = riskassessmentActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateRiskAssessmentFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.riskassessment?? throw new ArgumentNullException(nameof(request.riskassessment));
            var riskassessment = _mapper.Map<RiskAssessmentModel>(dto);
                if (riskassessment.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("RiskAssessment", riskassessment.ID.ToString()!);

            await _riskassessmentActions.ExecuteAllActionsAsync(riskassessment, "RiskAssessmentForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(riskassessment, "RiskAssessmentForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (riskassessment.Riskreductionpct > 9999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Risk Reduction (%).");
            if (!string.IsNullOrWhiteSpace(riskassessment.Assessmentcode) && riskassessment.Assessmentcode.Length > 30) throw new InvalidOperationException("Assessment No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(riskassessment.Methodologytype) && riskassessment.Methodologytype.Length > 30) throw new InvalidOperationException("Methodology (HEMP / RIA) length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(riskassessment.Documentrefno) && riskassessment.Documentrefno.Length > 50) throw new InvalidOperationException("Document Ref No length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(riskassessment.Assessmentstatus) && riskassessment.Assessmentstatus.Length > 40) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetRiskAssessmentById(riskassessment.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(riskassessment, existingForPerms, "RiskAssessment", 1028);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(riskassessment, "RiskReductionPct", "ROUND(((InitialRiskScore - ResidualRiskScore) * 100.0) / MAX(1, InitialRiskScore), 2)", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateRiskAssessmentForm(riskassessment);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _riskassessmentActions.ExecuteAllActionsAsync(riskassessment, "RiskAssessmentForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("RiskAssessment", result.Id.ToString()!, existingForPerms, riskassessment, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
