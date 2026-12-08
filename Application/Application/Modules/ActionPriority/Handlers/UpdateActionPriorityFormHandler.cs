using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ActionPriority;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ActionPriority;
using Application.Modules.ActionPriority.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ActionPriority.Handlers
{
    public class UpdateActionPriorityFormCommandHandler : IRequestHandler<UpdateActionPriorityFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IActionPriority _context;
        private readonly ActionPriorityRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ActionPriorityActions _actionpriorityActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateActionPriorityFormCommandHandler(
            IActionPriority context, ActionPriorityRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ActionPriorityActions actionpriorityActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _actionpriorityActions = actionpriorityActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateActionPriorityFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.actionpriority?? throw new ArgumentNullException(nameof(request.actionpriority));
            var actionpriority = _mapper.Map<ActionPriorityModel>(dto);
                if (actionpriority.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ActionPriority", actionpriority.ID.ToString()!);

            await _actionpriorityActions.ExecuteAllActionsAsync(actionpriority, "ActionPriorityForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(actionpriority, "ActionPriorityForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(actionpriority.Prioritycode) && actionpriority.Prioritycode.Length > 20) throw new InvalidOperationException("Priority Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(actionpriority.Priorityname) && actionpriority.Priorityname.Length > 60) throw new InvalidOperationException("Priority Name length exceeded. Maximum allowed is 60 characters.");

            var existingForPerms = await _context.GetActionPriorityById(actionpriority.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(actionpriority, existingForPerms, "ActionPriority", 1014);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateActionPriorityForm(actionpriority);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _actionpriorityActions.ExecuteAllActionsAsync(actionpriority, "ActionPriorityForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ActionPriority", result.Id.ToString()!, existingForPerms, actionpriority, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
