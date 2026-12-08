using MediatR;
using Interfaces;
using Application.Modules.BusinessUnit.Commands;

namespace Application.Modules.BusinessUnit.Handlers
{
    public class DeleteBusinessUnitHandler(IBusinessUnit context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteBusinessUnitCommand, bool>
    {
        private readonly IBusinessUnit _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteBusinessUnitCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("BusinessUnit", request.Id.ToString()!);
            var existingForAudit = await _context.GetBusinessUnitById(request.Id);
            var deleted = await _context.DeleteBusinessUnit(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("BusinessUnit", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("BusinessUnit", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
