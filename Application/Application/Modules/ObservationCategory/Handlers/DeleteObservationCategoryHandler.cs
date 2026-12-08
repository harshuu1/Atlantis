using MediatR;
using Interfaces;
using Application.Modules.ObservationCategory.Commands;

namespace Application.Modules.ObservationCategory.Handlers
{
    public class DeleteObservationCategoryHandler(IObservationCategory context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteObservationCategoryCommand, bool>
    {
        private readonly IObservationCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteObservationCategoryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ObservationCategory", request.Id.ToString()!);
            var existingForAudit = await _context.GetObservationCategoryById(request.Id);
            var deleted = await _context.DeleteObservationCategory(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ObservationCategory", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ObservationCategory", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
