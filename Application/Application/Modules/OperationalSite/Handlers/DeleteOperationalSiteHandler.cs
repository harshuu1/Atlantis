using MediatR;
using Interfaces;
using Application.Modules.OperationalSite.Commands;

namespace Application.Modules.OperationalSite.Handlers
{
    public class DeleteOperationalSiteHandler(IOperationalSite context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteOperationalSiteCommand, bool>
    {
        private readonly IOperationalSite _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteOperationalSiteCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("OperationalSite", request.Id.ToString()!);
            var existingForAudit = await _context.GetOperationalSiteById(request.Id);
            var deleted = await _context.DeleteOperationalSite(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("OperationalSite", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("OperationalSite", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
