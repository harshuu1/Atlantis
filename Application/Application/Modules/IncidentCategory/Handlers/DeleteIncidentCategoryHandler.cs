using MediatR;
using Interfaces;
using Application.Modules.IncidentCategory.Commands;

namespace Application.Modules.IncidentCategory.Handlers
{
    public class DeleteIncidentCategoryHandler(IIncidentCategory context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteIncidentCategoryCommand, bool>
    {
        private readonly IIncidentCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteIncidentCategoryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("IncidentCategory", request.Id.ToString()!);
            var existingForAudit = await _context.GetIncidentCategoryById(request.Id);
            var deleted = await _context.DeleteIncidentCategory(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("IncidentCategory", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("IncidentCategory", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
