using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ChecklistResponse;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ChecklistResponse.Commands;
using AutoMapper;
using Entities.Models.ChecklistResponse;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ChecklistResponse.Handlers
{
    public class CreateChecklistResponseFormCommandHandler : IRequestHandler<CreateChecklistResponseFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IChecklistResponse _context;
        private readonly ChecklistResponseRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ChecklistResponseActions _checklistresponseActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateChecklistResponseFormCommandHandler(
            IChecklistResponse context, ChecklistResponseRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ChecklistResponseActions checklistresponseActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _checklistresponseActions = checklistresponseActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateChecklistResponseFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.checklistresponse?? throw new ArgumentNullException(nameof(request.checklistresponse));
            var checklistresponse = _mapper.Map<ChecklistResponseModel>(dto);

            await _checklistresponseActions.ExecuteAllActionsAsync(checklistresponse, "ChecklistResponseForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(checklistresponse, "ChecklistResponseForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(checklistresponse.Questionref) && checklistresponse.Questionref.Length > 150)
                throw new InvalidOperationException("Question Reference length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(checklistresponse.Selectedanswer) && checklistresponse.Selectedanswer.Length > 30)
                throw new InvalidOperationException("Answer (Yes / No / NA) length exceeded. Maximum allowed is 30 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(checklistresponse, "ChecklistResponse", 1047);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateChecklistResponseForm(checklistresponse);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            checklistresponse.ID = result.Id;

            List<string> reportNames = await _checklistresponseActions.ExecuteAllActionsAsync(checklistresponse, "ChecklistResponseForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1047, "ChecklistResponse", result.Id.ToString()!, checklistresponse.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ChecklistResponse", result.Id.ToString()!, checklistresponse, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
