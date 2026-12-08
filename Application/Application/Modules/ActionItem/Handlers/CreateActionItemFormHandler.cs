using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ActionItem;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ActionItem.Commands;
using AutoMapper;
using Entities.Models.ActionItem;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ActionItem.Handlers
{
    public class CreateActionItemFormCommandHandler : IRequestHandler<CreateActionItemFormCommand, CreationResponseModel<Int32>>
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

        public CreateActionItemFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(CreateActionItemFormCommand request, CancellationToken cancellationToken)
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

            await _actionitemActions.ExecuteAllActionsAsync(actionitem, "ActionItemForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(actionitem, "ActionItemForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(actionitem.Actioncode) && actionitem.Actioncode.Length > 30)
                throw new InvalidOperationException("Action Item No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(actionitem.Sourcemodule) && actionitem.Sourcemodule.Length > 60)
                throw new InvalidOperationException("Source Module length exceeded. Maximum allowed is 60 characters.");
            if (!string.IsNullOrWhiteSpace(actionitem.Sourcerecordref) && actionitem.Sourcerecordref.Length > 50)
                throw new InvalidOperationException("Source Record Ref length exceeded. Maximum allowed is 50 characters.");
            if (!string.IsNullOrWhiteSpace(actionitem.Actionstatus) && actionitem.Actionstatus.Length > 40)
                throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(actionitem, "ActionItem", 1039);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateActionItemForm(actionitem);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            actionitem.ID = result.Id;

            List<string> reportNames = await _actionitemActions.ExecuteAllActionsAsync(actionitem, "ActionItemForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1039, "ActionItem", result.Id.ToString()!, actionitem.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ActionItem", result.Id.ToString()!, actionitem, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
