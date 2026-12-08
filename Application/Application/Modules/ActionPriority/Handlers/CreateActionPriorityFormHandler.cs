using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ActionPriority;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ActionPriority.Commands;
using AutoMapper;
using Entities.Models.ActionPriority;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ActionPriority.Handlers
{
    public class CreateActionPriorityFormCommandHandler : IRequestHandler<CreateActionPriorityFormCommand, CreationResponseModel<Int32>>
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

        public CreateActionPriorityFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(CreateActionPriorityFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.actionpriority?? throw new ArgumentNullException(nameof(request.actionpriority));
            var actionpriority = _mapper.Map<ActionPriorityModel>(dto);

            await _actionpriorityActions.ExecuteAllActionsAsync(actionpriority, "ActionPriorityForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(actionpriority, "ActionPriorityForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(actionpriority.Prioritycode) && actionpriority.Prioritycode.Length > 20)
                throw new InvalidOperationException("Priority Code length exceeded. Maximum allowed is 20 characters.");
            if (!string.IsNullOrWhiteSpace(actionpriority.Priorityname) && actionpriority.Priorityname.Length > 60)
                throw new InvalidOperationException("Priority Name length exceeded. Maximum allowed is 60 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(actionpriority, "ActionPriority", 1014);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateActionPriorityForm(actionpriority);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            actionpriority.ID = result.Id;

            List<string> reportNames = await _actionpriorityActions.ExecuteAllActionsAsync(actionpriority, "ActionPriorityForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1014, "ActionPriority", result.Id.ToString()!, actionpriority.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ActionPriority", result.Id.ToString()!, actionpriority, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
