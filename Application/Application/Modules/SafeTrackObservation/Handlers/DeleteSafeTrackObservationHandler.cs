using MediatR;
using Interfaces;
using Application.Modules.SafeTrackObservation.Commands;

namespace Application.Modules.SafeTrackObservation.Handlers
{
    public class DeleteSafeTrackObservationHandler(ISafeTrackObservation context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteSafeTrackObservationCommand, bool>
    {
        private readonly ISafeTrackObservation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteSafeTrackObservationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("SafeTrackObservation", request.Id.ToString()!);
            var existingForAudit = await _context.GetSafeTrackObservationById(request.Id);
            var deleted = await _context.DeleteSafeTrackObservation(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("SafeTrackObservation", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("SafeTrackObservation", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
