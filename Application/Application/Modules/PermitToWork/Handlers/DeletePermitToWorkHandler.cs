using MediatR;
using Interfaces;
using Application.Modules.PermitToWork.Commands;

namespace Application.Modules.PermitToWork.Handlers
{
    public class DeletePermitToWorkHandler(IPermitToWork context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeletePermitToWorkCommand, bool>
    {
        private readonly IPermitToWork _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeletePermitToWorkCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("PermitToWork", request.Id.ToString()!);
            var existingForAudit = await _context.GetPermitToWorkById(request.Id);
            var deleted = await _context.DeletePermitToWork(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("PermitToWork", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("PermitToWork", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
