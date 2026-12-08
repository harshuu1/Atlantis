using MediatR;
using Interfaces;
using Application.Modules.HseIncident.Commands;

namespace Application.Modules.HseIncident.Handlers
{
    public class DeleteHseIncidentHandler(IHseIncident context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteHseIncidentCommand, bool>
    {
        private readonly IHseIncident _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteHseIncidentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("HseIncident", request.Id.ToString()!);
            var existingForAudit = await _context.GetHseIncidentById(request.Id);
            var deleted = await _context.DeleteHseIncident(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("HseIncident", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("HseIncident", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
