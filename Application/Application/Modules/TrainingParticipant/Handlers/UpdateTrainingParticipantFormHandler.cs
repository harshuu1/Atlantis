using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.TrainingParticipant;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.TrainingParticipant;
using Application.Modules.TrainingParticipant.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.TrainingParticipant.Handlers
{
    public class UpdateTrainingParticipantFormCommandHandler : IRequestHandler<UpdateTrainingParticipantFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ITrainingParticipant _context;
        private readonly TrainingParticipantRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly TrainingParticipantActions _trainingparticipantActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public UpdateTrainingParticipantFormCommandHandler(
            ITrainingParticipant context, TrainingParticipantRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,TrainingParticipantActions trainingparticipantActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _trainingparticipantActions = trainingparticipantActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTrainingParticipantFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.trainingparticipant?? throw new ArgumentNullException(nameof(request.trainingparticipant));
            var trainingparticipant = _mapper.Map<TrainingParticipantModel>(dto);
                if (trainingparticipant.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("TrainingParticipant", trainingparticipant.ID.ToString()!);

            await _trainingparticipantActions.ExecuteAllActionsAsync(trainingparticipant, "TrainingParticipantForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(trainingparticipant, "TrainingParticipantForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (trainingparticipant.Assessmentscore > 999.99m) throw new InvalidOperationException("Please enter a valid allowed range for Score (%).");
            if (!string.IsNullOrWhiteSpace(trainingparticipant.Attendancestatus) && trainingparticipant.Attendancestatus.Length > 40) throw new InvalidOperationException("Attendance length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetTrainingParticipantById(trainingparticipant.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(trainingparticipant, existingForPerms, "TrainingParticipant", 1051);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateTrainingParticipantForm(trainingparticipant);
                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _trainingparticipantActions.ExecuteAllActionsAsync(trainingparticipant, "TrainingParticipantForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("TrainingParticipant", result.Id.ToString()!, existingForPerms, trainingparticipant, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
