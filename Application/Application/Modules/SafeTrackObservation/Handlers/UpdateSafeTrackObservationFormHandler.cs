using MediatR;
using Interfaces;
using Entities.Models.CreationResponse;
using BusinessRule.SafeTrackObservation;
using Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using AutoMapper;
using Entities.Models.SafeTrackObservation;
using Application.Modules.SafeTrackObservation.Commands;
using System.Transactions;
using System.Linq;
using System.Collections.Generic;
using System;

using static DapperDB.DapperDbContext;
namespace Application.Modules.SafeTrackObservation.Handlers
{
    public class UpdateSafeTrackObservationFormCommandHandler : IRequestHandler<UpdateSafeTrackObservationFormCommand, CreationResponseModel<Int32>>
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

        public UpdateSafeTrackObservationFormCommandHandler(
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

        public async Task<CreationResponseModel<Int32>> Handle(UpdateSafeTrackObservationFormCommand request, CancellationToken cancellationToken)
        {
            var dto = request.safetrackobservation?? throw new ArgumentNullException(nameof(request.safetrackobservation));
            var safetrackobservation = _mapper.Map<SafeTrackObservationModel>(dto);
                if (safetrackobservation.ID <= 0) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            await _workflow.EnsureRecordEditableAsync("SafeTrackObservation", safetrackobservation.ID.ToString()!);

            await _safetrackobservationActions.ExecuteAllActionsAsync(safetrackobservation, "SafeTrackObservationForm", false, false); // BEFORE SAVE: SetValue only

         //   string validationResult = await _rule.ValidateAllRule(safetrackobservation, "SafeTrackObservationForm");
         //    if (validationResult != "Validation passed")
             //   return new CreationResponseModel<Int32> { Id = (Int32)0, Message = validationResult };

            if (!string.IsNullOrWhiteSpace(safetrackobservation.Observationcode) && safetrackobservation.Observationcode.Length > 30) throw new InvalidOperationException("Card No length exceeded. Maximum allowed is 30 characters.");
            if (!string.IsNullOrWhiteSpace(safetrackobservation.Obsstatus) && safetrackobservation.Obsstatus.Length > 40) throw new InvalidOperationException("Status length exceeded. Maximum allowed is 40 characters.");

            var existingForPerms = await _context.GetSafeTrackObservationById(safetrackobservation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(safetrackobservation, existingForPerms, "SafeTrackObservation", 1023);
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var result = await _context.UpdateSafeTrackObservationForm(safetrackobservation);
            // Update SafeTrackObservation_ObservationTypes mapping table
            if (safetrackobservation.Observationtypes_ObservationCategoryIds != null)
            {
                await _context.DeleteSafeTrackObservation_ObservationTypesMappingsBySafeTrackObservationId(safetrackobservation.ID);
                if (!string.IsNullOrWhiteSpace(safetrackobservation.Observationtypes_ObservationCategoryIds))
                {
                    var observationtypesMappings = safetrackobservation.Observationtypes_ObservationCategoryIds
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(id => new SafeTrackObservation_ObservationTypesModel
                        {
                            SafeTrackObservationID = safetrackobservation.ID,
                            ObservationCategoryID = Int32.Parse(id)
                        }).ToList();
                    if (observationtypesMappings.Any())
                        await _context.SaveSafeTrackObservation_ObservationTypesMappings(observationtypesMappings);
                }
            }

                if (result == null) return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update form." };

            List<string> reportNames = await _safetrackobservationActions.ExecuteAllActionsAsync(safetrackobservation, "SafeTrackObservationForm", true, false);

            transaction.Complete();
            transaction.Dispose();

            await _auditLog.LogUpdateDeltaAsync("SafeTrackObservation", result.Id.ToString()!, existingForPerms, safetrackobservation, dto.ChangeReason);

            return new CreationResponseModel<Int32>
            {
                Id = (Int32)result.Id,
                Message = "Form updated successfully",
                ExtraData = reportNames
            };
        }
    }
}
