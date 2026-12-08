using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.JourneyPlan;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.JourneyPlan;
using Application.Modules.JourneyPlan.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.JourneyPlan.Handlers
{
    public class UpdateJourneyPlanFormCommandHandler : IRequestHandler<UpdateJourneyPlanFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IJourneyPlan _context;
        private readonly JourneyPlanRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JourneyPlanActions _journeyplanActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateJourneyPlanFormCommandHandler(
            IJourneyPlan context, JourneyPlanRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,JourneyPlanActions journeyplanActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _journeyplanActions = journeyplanActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateJourneyPlanFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.journeyplan?? throw new ArgumentNullException(nameof(request.journeyplan));
            var journeyplan = _mapper.Map<JourneyPlanModel>(dto);
                if (journeyplan.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("JourneyPlan", journeyplan.ID.ToString()!);

            await _journeyplanActions.ExecuteAllActionsAsync(journeyplan, "JourneyPlanForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(journeyplan, "JourneyPlanForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (journeyplan.Estimateddistancekm > 99999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Distance (km).");
            if (!string.IsNullOrWhiteSpace(journeyplan.Journeynumber) && journeyplan.Journeynumber.Length > 30) throw new InvalidOperationException("Journey No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(journeyplan.Departurepoint) && journeyplan.Departurepoint.Length > 120) throw new InvalidOperationException("Departure Point length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(journeyplan.Destinationpoint) && journeyplan.Destinationpoint.Length > 120) throw new InvalidOperationException("Destination Point length exceeded. Maximum allowed is 120 characters.");
            if (!string.IsNullOrWhiteSpace(journeyplan.Journeystatus) && journeyplan.Journeystatus.Length > 40) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetJourneyPlanById(journeyplan.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(journeyplan, existingForPerms, "JourneyPlan", 1032);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateJourneyPlanForm(journeyplan);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _journeyplanActions.ExecuteAllActionsAsync(journeyplan, "JourneyPlanForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("JourneyPlan", result.Id.ToString()!, existingForPerms, journeyplan, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
