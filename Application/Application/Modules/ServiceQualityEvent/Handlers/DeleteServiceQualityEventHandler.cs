using MediatR;
using Interfaces;
using Application.Modules.ServiceQualityEvent.Commands;

namespace Application.Modules.ServiceQualityEvent.Handlers
{
    public class DeleteServiceQualityEventHandler(IServiceQualityEvent context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteServiceQualityEventCommand, bool>
    {
        private readonly IServiceQualityEvent _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteServiceQualityEventCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ServiceQualityEvent", request.Id.ToString()!);
            var existingForAudit = await _context.GetServiceQualityEventById(request.Id);
            var deleted = await _context.DeleteServiceQualityEvent(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ServiceQualityEvent", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ServiceQualityEvent", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
