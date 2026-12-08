using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.PortalDiscussion;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.PortalDiscussion;
using Application.Modules.PortalDiscussion.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.PortalDiscussion.Handlers
{
    public class UpdatePortalDiscussionFormCommandHandler : IRequestHandler<UpdatePortalDiscussionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IPortalDiscussion _context;
        private readonly PortalDiscussionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly PortalDiscussionActions _portaldiscussionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdatePortalDiscussionFormCommandHandler(
            IPortalDiscussion context, PortalDiscussionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,PortalDiscussionActions portaldiscussionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _portaldiscussionActions = portaldiscussionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePortalDiscussionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.portaldiscussion?? throw new ArgumentNullException(nameof(request.portaldiscussion));
            var portaldiscussion = _mapper.Map<PortalDiscussionModel>(dto);
                if (portaldiscussion.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("PortalDiscussion", portaldiscussion.ID.ToString()!);

            await _portaldiscussionActions.ExecuteAllActionsAsync(portaldiscussion, "PortalDiscussionForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(portaldiscussion, "PortalDiscussionForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(portaldiscussion.Topiccode) && portaldiscussion.Topiccode.Length > 25) throw new InvalidOperationException("Topic Code length exceeded. Maximum allowed is 25 characters.");
            if (!string.IsNullOrWhiteSpace(portaldiscussion.Topictitle) && portaldiscussion.Topictitle.Length > 200) throw new InvalidOperationException("Topic / Ticker Headline length exceeded. Maximum allowed is 200 characters.");
            if (!string.IsNullOrWhiteSpace(portaldiscussion.Posttype) && portaldiscussion.Posttype.Length > 40) throw new InvalidOperationException("Channel (Forum / TickerAlert) length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetPortalDiscussionById(portaldiscussion.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(portaldiscussion, existingForPerms, "PortalDiscussion", 1042);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdatePortalDiscussionForm(portaldiscussion);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _portaldiscussionActions.ExecuteAllActionsAsync(portaldiscussion, "PortalDiscussionForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("PortalDiscussion", result.Id.ToString()!, existingForPerms, portaldiscussion, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
