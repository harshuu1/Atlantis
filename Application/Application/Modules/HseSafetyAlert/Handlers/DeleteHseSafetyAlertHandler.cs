using MediatR;
using Interfaces;
using Application.Modules.HseSafetyAlert.Commands;

namespace Application.Modules.HseSafetyAlert.Handlers
{
    public class DeleteHseSafetyAlertHandler(IHseSafetyAlert context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteHseSafetyAlertCommand, bool>
    {
        private readonly IHseSafetyAlert _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteHseSafetyAlertCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("HseSafetyAlert", request.Id.ToString()!);
            var existingForAudit = await _context.GetHseSafetyAlertById(request.Id);
            var deleted = await _context.DeleteHseSafetyAlert(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("HseSafetyAlert", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("HseSafetyAlert", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
