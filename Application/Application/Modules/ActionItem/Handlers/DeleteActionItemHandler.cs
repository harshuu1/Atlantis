using MediatR;
using Interfaces;
using Application.Modules.ActionItem.Commands;

namespace Application.Modules.ActionItem.Handlers
{
    public class DeleteActionItemHandler(IActionItem context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteActionItemCommand, bool>
    {
        private readonly IActionItem _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteActionItemCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ActionItem", request.Id.ToString()!);
            var existingForAudit = await _context.GetActionItemById(request.Id);
            var deleted = await _context.DeleteActionItem(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ActionItem", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ActionItem", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
