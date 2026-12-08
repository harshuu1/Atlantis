using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.MeetingMinuteItem;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.MeetingMinuteItem;
using Application.Modules.MeetingMinuteItem.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.MeetingMinuteItem.Handlers
{
    public class UpdateMeetingMinuteItemFormCommandHandler : IRequestHandler<UpdateMeetingMinuteItemFormCommand, CreationResponseModel<Int32>>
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

        public UpdateMeetingMinuteItemFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateMeetingMinuteItemFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.meetingminuteitem?? throw new ArgumentNullException(nameof(request.meetingminuteitem));
            var meetingminuteitem = _mapper.Map<MeetingMinuteItemModel>(dto);
                if (meetingminuteitem.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("MeetingMinuteItem", meetingminuteitem.ID.ToString()!);

            await _meetingminuteitemActions.ExecuteAllActionsAsync(meetingminuteitem, "MeetingMinuteItemForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(meetingminuteitem, "MeetingMinuteItemForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(meetingminuteitem.Discussiontopic) && meetingminuteitem.Discussiontopic.Length > 180) throw new InvalidOperationException("Agenda / Discussion Point length exceeded. Maximum allowed is 180 characters.");

            var existingForPerms = await _context.GetMeetingMinuteItemById(meetingminuteitem.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(meetingminuteitem, existingForPerms, "MeetingMinuteItem", 1052);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateMeetingMinuteItemForm(meetingminuteitem);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _meetingminuteitemActions.ExecuteAllActionsAsync(meetingminuteitem, "MeetingMinuteItemForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("MeetingMinuteItem", result.Id.ToString()!, existingForPerms, meetingminuteitem, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
