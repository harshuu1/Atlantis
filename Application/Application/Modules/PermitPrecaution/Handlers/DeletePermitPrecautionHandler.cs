using MediatR;
using Interfaces;
using Application.Modules.PermitPrecaution.Commands;

namespace Application.Modules.PermitPrecaution.Handlers
{
    public class DeletePermitPrecautionHandler(IPermitPrecaution context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeletePermitPrecautionCommand, bool>
    {
        private readonly IPermitPrecaution _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeletePermitPrecautionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("PermitPrecaution", request.Id.ToString()!);
            var existingForAudit = await _context.GetPermitPrecautionById(request.Id);
            var deleted = await _context.DeletePermitPrecaution(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("PermitPrecaution", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("PermitPrecaution", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
