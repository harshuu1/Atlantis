using MediatR;
using Interfaces;
using Application.Modules.PermitTypeMaster.Commands;

namespace Application.Modules.PermitTypeMaster.Handlers
{
    public class DeletePermitTypeMasterHandler(IPermitTypeMaster context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeletePermitTypeMasterCommand, bool>
    {
        private readonly IPermitTypeMaster _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeletePermitTypeMasterCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("PermitTypeMaster", request.Id.ToString()!);
            var existingForAudit = await _context.GetPermitTypeMasterById(request.Id);
            var deleted = await _context.DeletePermitTypeMaster(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("PermitTypeMaster", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("PermitTypeMaster", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
