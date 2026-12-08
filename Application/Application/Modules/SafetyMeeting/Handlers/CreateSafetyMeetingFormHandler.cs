using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.SafetyMeeting;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.SafetyMeeting.Commands;
using AutoMapper;
using Entities.Models.SafetyMeeting;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.SafetyMeeting.Handlers
{
    public class CreateSafetyMeetingFormCommandHandler : IRequestHandler<CreateSafetyMeetingFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ISafetyMeeting _context;
        private readonly SafetyMeetingRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly SafetyMeetingActions _safetymeetingActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateSafetyMeetingFormCommandHandler(
            ISafetyMeeting context, SafetyMeetingRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,SafetyMeetingActions safetymeetingActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _safetymeetingActions = safetymeetingActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateSafetyMeetingFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.safetymeeting?? throw new ArgumentNullException(nameof(request.safetymeeting));
            var safetymeeting = _mapper.Map<SafetyMeetingModel>(dto);

            await _safetymeetingActions.ExecuteAllActionsAsync(safetymeeting, "SafetyMeetingForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(safetymeeting, "SafetyMeetingForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(safetymeeting.Meetingcode) && safetymeeting.Meetingcode.Length > 30)
                throw new InvalidOperationException("Meeting Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(safetymeeting.Meetingtitle) && safetymeeting.Meetingtitle.Length > 200)
                throw new InvalidOperationException("Meeting Subject length exceeded. Maximum allowed is 200 characters.");
            if (!string.IsNullOrWhiteSpace(safetymeeting.Meetingstatus) && safetymeeting.Meetingstatus.Length > 40)
                throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(safetymeeting, "SafetyMeeting", 1036);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateSafetyMeetingForm(safetymeeting);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            safetymeeting.ID = result.Id;

            List<string> reportNames = await _safetymeetingActions.ExecuteAllActionsAsync(safetymeeting, "SafetyMeetingForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1036, "SafetyMeeting", result.Id.ToString()!, safetymeeting.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("SafetyMeeting", result.Id.ToString()!, safetymeeting, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
