using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ChecklistQuestion;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.ChecklistQuestion.Commands;
using AutoMapper;
using Entities.Models.ChecklistQuestion;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.ChecklistQuestion.Handlers
{
    public class CreateChecklistQuestionFormCommandHandler : IRequestHandler<CreateChecklistQuestionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly IChecklistQuestion _context;
        private readonly ChecklistQuestionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ChecklistQuestionActions _checklistquestionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateChecklistQuestionFormCommandHandler(
            IChecklistQuestion context, ChecklistQuestionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,ChecklistQuestionActions checklistquestionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _checklistquestionActions = checklistquestionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateChecklistQuestionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.checklistquestion?? throw new ArgumentNullException(nameof(request.checklistquestion));
            var checklistquestion = _mapper.Map<ChecklistQuestionModel>(dto);

            await _checklistquestionActions.ExecuteAllActionsAsync(checklistquestion, "ChecklistQuestionForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(checklistquestion, "ChecklistQuestionForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(checklistquestion.Sectiontitle) && checklistquestion.Sectiontitle.Length > 100)
                throw new InvalidOperationException("Checklist Section length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(checklistquestion.Responsetype) && checklistquestion.Responsetype.Length > 40)
                throw new InvalidOperationException("Response Option Set length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(checklistquestion, "ChecklistQuestion", 1046);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateChecklistQuestionForm(checklistquestion);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            checklistquestion.ID = result.Id;

            List<string> reportNames = await _checklistquestionActions.ExecuteAllActionsAsync(checklistquestion, "ChecklistQuestionForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1046, "ChecklistQuestion", result.Id.ToString()!, checklistquestion.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("ChecklistQuestion", result.Id.ToString()!, checklistquestion, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
