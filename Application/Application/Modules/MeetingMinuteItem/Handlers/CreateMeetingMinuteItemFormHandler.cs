using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.MeetingMinuteItem;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.MeetingMinuteItem.Commands;
using AutoMapper;
using Entities.Models.MeetingMinuteItem;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.MeetingMinuteItem.Handlers
{
    public class CreateMeetingMinuteItemFormCommandHandler : IRequestHandler<CreateMeetingMinuteItemFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IMeetingMinuteItem _context;
        private readonly MeetingMinuteItemRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly MeetingMinuteItemActions _meetingminuteitemActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateMeetingMinuteItemFormCommandHandler(
            IMeetingMinuteItem context, MeetingMinuteItemRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,MeetingMinuteItemActions meetingminuteitemActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _meetingminuteitemActions = meetingminuteitemActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateMeetingMinuteItemFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.meetingminuteitem?? throw new ArgumentNullException(nameof(request.meetingminuteitem));
            var meetingminuteitem = _mapper.Map<MeetingMinuteItemModel>(dto);

            await _meetingminuteitemActions.ExecuteAllActionsAsync(meetingminuteitem, "MeetingMinuteItemForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(meetingminuteitem, "MeetingMinuteItemForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(meetingminuteitem.Discussiontopic) && meetingminuteitem.Discussiontopic.Length > 180)
                throw new InvalidOperationException("Agenda / Discussion Point length exceeded. Maximum allowed is 180 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(meetingminuteitem, "MeetingMinuteItem", 1052);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateMeetingMinuteItemForm(meetingminuteitem);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            meetingminuteitem.ID = result.Id;

            List<string> reportNames = await _meetingminuteitemActions.ExecuteAllActionsAsync(meetingminuteitem, "MeetingMinuteItemForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1052, "MeetingMinuteItem", result.Id.ToString()!, meetingminuteitem.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("MeetingMinuteItem", result.Id.ToString()!, meetingminuteitem, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
