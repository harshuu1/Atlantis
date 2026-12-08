using MediatR;
using Interfaces;
using Application.Modules.SafeTrackObservation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.SafeTrackObservation.Handlers
{
    public class UpdateSafeTrackObservationHandler(ISafeTrackObservation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateSafeTrackObservationCommand, CreationResponseModel<Int32>>
    {
        private readonly ISafeTrackObservation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateSafeTrackObservationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("SafeTrackObservation", request.SafeTrackObservation.ID.ToString()!);
            var existingForPerms = await _context.GetSafeTrackObservationById(request.SafeTrackObservation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.SafeTrackObservation, existingForPerms, "SafeTrackObservation");
            var result = await _context.UpdateSafeTrackObservation(request.SafeTrackObservation);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("SafeTrackObservation", request.SafeTrackObservation.ID.ToString()!, existingForPerms, request.SafeTrackObservation);
            }
            return result!;
        }
    }
}
