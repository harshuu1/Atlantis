using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ActionItem;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ActionItem;
using Application.Modules.ActionItem.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ActionItem.Handlers
{
    public class UpdateActionItemFormCommandHandler : IRequestHandler<UpdateActionItemFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IActionItem _context;
        private readonly ActionItemRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ActionItemActions _actionitemActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateActionItemFormCommandHandler(
            IActionItem context, ActionItemRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ActionItemActions actionitemActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _actionitemActions = actionitemActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateActionItemFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.actionitem?? throw new ArgumentNullException(nameof(request.actionitem));
            var actionitem = _mapper.Map<ActionItemModel>(dto);

            if (!string.IsNullOrEmpty(actionitem.ApproverSignOffBase64))
            {
                try
                {
                    var base64 = actionitem.ApproverSignOffBase64.Contains(",") ? actionitem.ApproverSignOffBase64.Split(',')[1] : actionitem.ApproverSignOffBase64;
                    actionitem.ApproverSignOff = Convert.FromBase64String(base64);
                }
                catch (Exception ex)
                {
                    var failSig = ex.Message;
                }
            }
                if (actionitem.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ActionItem", actionitem.ID.ToString()!);

            await _actionitemActions.ExecuteAllActionsAsync(actionitem, "ActionItemForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(actionitem, "ActionItemForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(actionitem.Actioncode) && actionitem.Actioncode.Length > 30) throw new InvalidOperationException("Action Item No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(actionitem.Sourcemodule) && actionitem.Sourcemodule.Length > 60) throw new InvalidOperationException("Source Module length exceeded. Maximum allowed is 60 characters.");
            if (!string.IsNullOrWhiteSpace(actionitem.Sourcerecordref) && actionitem.Sourcerecordref.Length > 50) throw new InvalidOperationException("Source Record Ref length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(actionitem.Actionstatus) && actionitem.Actionstatus.Length > 40) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetActionItemById(actionitem.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(actionitem, existingForPerms, "ActionItem", 1039);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateActionItemForm(actionitem);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _actionitemActions.ExecuteAllActionsAsync(actionitem, "ActionItemForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ActionItem", result.Id.ToString()!, existingForPerms, actionitem, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
