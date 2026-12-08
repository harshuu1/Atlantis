using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.HseInvestigation;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.HseInvestigation;
using Application.Modules.HseInvestigation.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.HseInvestigation.Handlers
{
    public class UpdateHseInvestigationFormCommandHandler : IRequestHandler<UpdateHseInvestigationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IHseInvestigation _context;
        private readonly HseInvestigationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly HseInvestigationActions _hseinvestigationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateHseInvestigationFormCommandHandler(
            IHseInvestigation context, HseInvestigationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,HseInvestigationActions hseinvestigationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _hseinvestigationActions = hseinvestigationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHseInvestigationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.hseinvestigation?? throw new ArgumentNullException(nameof(request.hseinvestigation));
            var hseinvestigation = _mapper.Map<HseInvestigationModel>(dto);

            if (!string.IsNullOrEmpty(hseinvestigation.LeadSignOffBase64))
            {
                try
                {
                    var base64 = hseinvestigation.LeadSignOffBase64.Contains(",") ? hseinvestigation.LeadSignOffBase64.Split(',')[1] : hseinvestigation.LeadSignOffBase64;
                    hseinvestigation.LeadSignOff = Convert.FromBase64String(base64);
                }
                catch (Exception ex)
                {
                    var failSig = ex.Message;
                }
            }
                if (hseinvestigation.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("HseInvestigation", hseinvestigation.ID.ToString()!);

            await _hseinvestigationActions.ExecuteAllActionsAsync(hseinvestigation, "HseInvestigationForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(hseinvestigation, "HseInvestigationForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(hseinvestigation.Investigationno) && hseinvestigation.Investigationno.Length > 30) throw new InvalidOperationException("Investigation No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(hseinvestigation.Investigationstatus) && hseinvestigation.Investigationstatus.Length > 40) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetHseInvestigationById(hseinvestigation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(hseinvestigation, existingForPerms, "HseInvestigation", 1019);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(hseinvestigation, "InvestigationRiskScore", "ProbabilityRating * PotentialSeverity", null);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateHseInvestigationForm(hseinvestigation);
            // Update HseInvestigation_RootCauseFactors mapping table
            if (hseinvestigation.Rootcausefactors_RootCauseFactorIds != null)
            {
                await _context.DeleteHseInvestigation_RootCauseFactorsMappingsByHseInvestigationId(hseinvestigation.ID);
                if (!string.IsNullOrWhiteSpace(hseinvestigation.Rootcausefactors_RootCauseFactorIds))
                {
                    var rootcausefactorsMappings = hseinvestigation.Rootcausefactors_RootCauseFactorIds
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(id => new HseInvestigation_RootCauseFactorsModel
                        {
                            HseInvestigationID = hseinvestigation.ID,
                            RootCauseFactorID = Int32.Parse(id)
                        }).ToList();
                    if (rootcausefactorsMappings.Any())
                        await _context.SaveHseInvestigation_RootCauseFactorsMappings(rootcausefactorsMappings);
                }
            }

                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _hseinvestigationActions.ExecuteAllActionsAsync(hseinvestigation, "HseInvestigationForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("HseInvestigation", result.Id.ToString()!, existingForPerms, hseinvestigation, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
