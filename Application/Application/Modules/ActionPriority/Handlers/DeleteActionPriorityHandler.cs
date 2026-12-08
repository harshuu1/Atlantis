using MediatR;
using Interfaces;
using Application.Modules.ActionPriority.Commands;

namespace Application.Modules.ActionPriority.Handlers
{
    public class DeleteActionPriorityHandler(IActionPriority context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteActionPriorityCommand, bool>
    {
        private readonly IActionPriority _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteActionPriorityCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ActionPriority", request.Id.ToString()!);
            var existingForAudit = await _context.GetActionPriorityById(request.Id);
            var deleted = await _context.DeleteActionPriority(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ActionPriority", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ActionPriority", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
