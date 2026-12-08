using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.SafeTrackObservation;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Application.Modules.SafeTrackObservation.Commands;
using AutoMapper;
using Entities.Models.SafeTrackObservation;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Transactions;

namespace Application.Modules.SafeTrackObservation.Handlers
{
    public class CreateSafeTrackObservationFormCommandHandler : IRequestHandler<CreateSafeTrackObservationFormCommand, CreationResponseModel<Int32>>
    {
        private readonly IMapper _mapper;
        private readonly ISafeTrackObservation _context;
        private readonly SafeTrackObservationRule _rule;
        private readonly MailService _mailService;
        private readonly MailMethodService _mailMethodService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IReportsService _reportsService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly SafeTrackObservationActions _safetrackobservationActions;
        private readonly IWorkflow _workflow;
        private readonly IFieldPermission _fieldPermission;
        private readonly IAuditLogInterceptor _auditLog;

        public CreateSafeTrackObservationFormCommandHandler(
            ISafeTrackObservation context, SafeTrackObservationRule rule,IMapper mapper, MailService mailService,MailMethodService mailMethodService,
            IWebHostEnvironment env, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IReportsService reportsService,SafeTrackObservationActions safetrackobservationActions, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog)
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
            _safetrackobservationActions = safetrackobservationActions;
            _workflow = workflow;
            _fieldPermission = fieldPermission;
            _auditLog = auditLog;
        }

        public async Task<CreationResponseModel<Int32>> Handle(CreateSafeTrackObservationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.safetrackobservation?? throw new ArgumentNullException(nameof(request.safetrackobservation));
            var safetrackobservation = _mapper.Map<SafeTrackObservationModel>(dto);

            await _safetrackobservationActions.ExecuteAllActionsAsync(safetrackobservation, "SafeTrackObservationForm", false, true); // BEFORE SAVE: SetValue only
         //    string validationResult = await _rule.ValidateAllRule(safetrackobservation, "SafeTrackObservationForm");
         //   if (validationResult != "Validation passed")
          //     return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(safetrackobservation.Observationcode) && safetrackobservation.Observationcode.Length > 30)
                throw new InvalidOperationException("Card No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(safetrackobservation.Obsstatus) && safetrackobservation.Obsstatus.Length > 40)
                throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            await _fieldPermission.ApplyCreatePermissionsAsync(safetrackobservation, "SafeTrackObservation", 1023);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.CreateSafeTrackObservationForm(safetrackobservation);
                 if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to create form." };

            safetrackobservation.ID = result.Id;

            // Save SafeTrackObservation_ObservationTypes mapping table
            if (!string.IsNullOrWhiteSpace(safetrackobservation.Observationtypes_ObservationCategoryIds))
            {

                var observationtypesMappings = safetrackobservation.Observationtypes_ObservationCategoryIds
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => new SafeTrackObservation_ObservationTypesModel
                    {
                        SafeTrackObservationID = safetrackobservation.ID,
                        ObservationCategoryID = Int32.Parse(id)
                    }).ToList();

                if (observationtypesMappings.Any())
                    await _context.SaveSafeTrackObservation_ObservationTypesMappings(observationtypesMappings);
            }

            List<string> reportNames = await _safetrackobservationActions.ExecuteAllActionsAsync(safetrackobservation, "SafeTrackObservationForm", true, true); // AFTER SAVE: Report/Email only

            await _workflow.InitializeWorkflowIfEnabledAsync(1023, "SafeTrackObservation", result.Id.ToString()!, safetrackobservation.CREATEDBY);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogCreateAsync("SafeTrackObservation", result.Id.ToString()!, safetrackobservation, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form created successfully",
                ExtraData = reportNames
            };
        }
    }
}
