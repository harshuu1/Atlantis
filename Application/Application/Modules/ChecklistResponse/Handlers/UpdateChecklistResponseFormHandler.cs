using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.ChecklistResponse;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.ChecklistResponse;
using Application.Modules.ChecklistResponse.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.ChecklistResponse.Handlers
{
    public class UpdateChecklistResponseFormCommandHandler : IRequestHandler<UpdateChecklistResponseFormCommand, CreationResponseModel<Int32>>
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

        public UpdateChecklistResponseFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateChecklistResponseFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.checklistresponse?? throw new ArgumentNullException(nameof(request.checklistresponse));
            var checklistresponse = _mapper.Map<ChecklistResponseModel>(dto);
                if (checklistresponse.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("ChecklistResponse", checklistresponse.ID.ToString()!);

            await _checklistresponseActions.ExecuteAllActionsAsync(checklistresponse, "ChecklistResponseForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(checklistresponse, "ChecklistResponseForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(checklistresponse.Questionref) && checklistresponse.Questionref.Length > 150) throw new InvalidOperationException("Question Reference length exceeded. Maximum allowed is 150 characters.");
            if (!string.IsNullOrWhiteSpace(checklistresponse.Selectedanswer) && checklistresponse.Selectedanswer.Length > 30) throw new InvalidOperationException("Answer (Yes / No / NA) length exceeded. Maximum allowed is 30 characters.");

            var existingForPerms = await _context.GetChecklistResponseById(checklistresponse.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(checklistresponse, existingForPerms, "ChecklistResponse", 1047);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateChecklistResponseForm(checklistresponse);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _checklistresponseActions.ExecuteAllActionsAsync(checklistresponse, "ChecklistResponseForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("ChecklistResponse", result.Id.ToString()!, existingForPerms, checklistresponse, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
