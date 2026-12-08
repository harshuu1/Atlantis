using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ServiceQualityEvent;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ServiceQualityEvent;
using Application.Modules.ServiceQualityEvent.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ServiceQualityEvent.Handlers
{
    public class UpdateServiceQualityEventFormCommandHandler : IRequestHandler<UpdateServiceQualityEventFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IServiceQualityEvent _context;
        private readonly ServiceQualityEventRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ServiceQualityEventActions _servicequalityeventActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateServiceQualityEventFormCommandHandler(
            IServiceQualityEvent context, ServiceQualityEventRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ServiceQualityEventActions servicequalityeventActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _servicequalityeventActions = servicequalityeventActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateServiceQualityEventFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.servicequalityevent?? throw new ArgumentNullException(nameof(request.servicequalityevent));
            var servicequalityevent = _mapper.Map<ServiceQualityEventModel>(dto);
                if (servicequalityevent.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ServiceQualityEvent", servicequalityevent.ID.ToString()!);

            await _servicequalityeventActions.ExecuteAllActionsAsync(servicequalityevent, "ServiceQualityEventForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(servicequalityevent, "ServiceQualityEventForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (servicequalityevent.Nonproductivehours > 99999999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Non-Productive Hours.");
            if (!string.IsNullOrWhiteSpace(servicequalityevent.Sqnumber) && servicequalityevent.Sqnumber.Length > 30) throw new InvalidOperationException("SQ Event No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(servicequalityevent.Failuretype) && servicequalityevent.Failuretype.Length > 100) throw new InvalidOperationException("Failure Type length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(servicequalityevent.Sqstatus) && servicequalityevent.Sqstatus.Length > 40) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetServiceQualityEventById(servicequalityevent.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(servicequalityevent, existingForPerms, "ServiceQualityEvent", 1022);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(servicequalityevent, "EstimatedImpactCost", "NonProductiveHours * HourlyRate", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateServiceQualityEventForm(servicequalityevent);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _servicequalityeventActions.ExecuteAllActionsAsync(servicequalityevent, "ServiceQualityEventForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ServiceQualityEvent", result.Id.ToString()!, existingForPerms, servicequalityevent, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
