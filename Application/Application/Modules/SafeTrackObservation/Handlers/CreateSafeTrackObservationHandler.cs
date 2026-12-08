using MediatR;
using Interfaces;
using Application.Modules.SafeTrackObservation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.SafeTrackObservation.Handlers
{
    public class CreateSafeTrackObservationHandler(ISafeTrackObservation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateSafeTrackObservationCommand, CreationResponseModel<Int32>>
    {
        private readonly ISafeTrackObservation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateSafeTrackObservationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.SafeTrackObservation, "SafeTrackObservation");
            var result = await _context.CreateSafeTrackObservation(request.SafeTrackObservation);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "SafeTrackObservation", result.Id.ToString()!, request.SafeTrackObservation.CREATEDBY);
                await _auditLog.LogCreateAsync("SafeTrackObservation", result.Id.ToString()!, request.SafeTrackObservation);
            }
            return result!;
        }
    }
}
