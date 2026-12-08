using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ChecklistQuestion;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ChecklistQuestion;
using Application.Modules.ChecklistQuestion.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ChecklistQuestion.Handlers
{
    public class UpdateChecklistQuestionFormCommandHandler : IRequestHandler<UpdateChecklistQuestionFormCommand, CreationResponseModel<Int32>>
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

        public UpdateChecklistQuestionFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateChecklistQuestionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.checklistquestion?? throw new ArgumentNullException(nameof(request.checklistquestion));
            var checklistquestion = _mapper.Map<ChecklistQuestionModel>(dto);
                if (checklistquestion.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ChecklistQuestion", checklistquestion.ID.ToString()!);

            await _checklistquestionActions.ExecuteAllActionsAsync(checklistquestion, "ChecklistQuestionForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(checklistquestion, "ChecklistQuestionForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(checklistquestion.Sectiontitle) && checklistquestion.Sectiontitle.Length > 100) throw new InvalidOperationException("Checklist Section length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(checklistquestion.Responsetype) && checklistquestion.Responsetype.Length > 40) throw new InvalidOperationException("Response Option Set length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetChecklistQuestionById(checklistquestion.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(checklistquestion, existingForPerms, "ChecklistQuestion", 1046);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateChecklistQuestionForm(checklistquestion);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _checklistquestionActions.ExecuteAllActionsAsync(checklistquestion, "ChecklistQuestionForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ChecklistQuestion", result.Id.ToString()!, existingForPerms, checklistquestion, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
