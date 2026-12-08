using MediatR;
using Interfaces;
using Application.Modules.PortalDiscussion.Commands;

namespace Application.Modules.PortalDiscussion.Handlers
{
    public class DeletePortalDiscussionHandler(IPortalDiscussion context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeletePortalDiscussionCommand, bool>
    {
        private readonly IPortalDiscussion _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeletePortalDiscussionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("PortalDiscussion", request.Id.ToString()!);
            var existingForAudit = await _context.GetPortalDiscussionById(request.Id);
            var deleted = await _context.DeletePortalDiscussion(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("PortalDiscussion", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("PortalDiscussion", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
