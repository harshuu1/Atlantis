using MediatR;
using Interfaces;
using Application.Modules.HazardControlItem.Commands;

namespace Application.Modules.HazardControlItem.Handlers
{
    public class DeleteHazardControlItemHandler(IHazardControlItem context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteHazardControlItemCommand, bool>
    {
        private readonly IHazardControlItem _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteHazardControlItemCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("HazardControlItem", request.Id.ToString()!);
            var existingForAudit = await _context.GetHazardControlItemById(request.Id);
            var deleted = await _context.DeleteHazardControlItem(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("HazardControlItem", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("HazardControlItem", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
