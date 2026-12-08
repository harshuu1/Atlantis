using MediatR;
using Interfaces;
using Application.Modules.PermitPrecautionLog.Commands;

namespace Application.Modules.PermitPrecautionLog.Handlers
{
    public class DeletePermitPrecautionLogHandler(IPermitPrecautionLog context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeletePermitPrecautionLogCommand, bool>
    {
        private readonly IPermitPrecautionLog _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeletePermitPrecautionLogCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("PermitPrecautionLog", request.Id.ToString()!);
            var existingForAudit = await _context.GetPermitPrecautionLogById(request.Id);
            var deleted = await _context.DeletePermitPrecautionLog(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("PermitPrecautionLog", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("PermitPrecautionLog", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
