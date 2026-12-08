using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.TrainingSession;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.TrainingSession;
using Application.Modules.TrainingSession.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.TrainingSession.Handlers
{
    public class UpdateTrainingSessionFormCommandHandler : IRequestHandler<UpdateTrainingSessionFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ITrainingSession _context;
        private readonly TrainingSessionRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly TrainingSessionActions _trainingsessionActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateTrainingSessionFormCommandHandler(
            ITrainingSession context, TrainingSessionRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,TrainingSessionActions trainingsessionActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _trainingsessionActions = trainingsessionActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTrainingSessionFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.trainingsession?? throw new ArgumentNullException(nameof(request.trainingsession));
            var trainingsession = _mapper.Map<TrainingSessionModel>(dto);
                if (trainingsession.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("TrainingSession", trainingsession.ID.ToString()!);

            await _trainingsessionActions.ExecuteAllActionsAsync(trainingsession, "TrainingSessionForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(trainingsession, "TrainingSessionForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(trainingsession.Sessioncode) && trainingsession.Sessioncode.Length > 30) throw new InvalidOperationException("Session Code length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(trainingsession.Instructorname) && trainingsession.Instructorname.Length > 100) throw new InvalidOperationException("Lead Instructor length exceeded. Maximum allowed is 100 characters.");
            if (!string.IsNullOrWhiteSpace(trainingsession.Sessionstatus) && trainingsession.Sessionstatus.Length > 40) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetTrainingSessionById(trainingsession.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(trainingsession, existingForPerms, "TrainingSession", 1033);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(trainingsession, "TotalSessionCost", "EnrolledCount * CostPerParticipant", 2);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateTrainingSessionForm(trainingsession);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _trainingsessionActions.ExecuteAllActionsAsync(trainingsession, "TrainingSessionForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("TrainingSession", result.Id.ToString()!, existingForPerms, trainingsession, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
