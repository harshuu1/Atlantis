using MediatR;
using Interfaces;
using Application.Modules.RootCauseFactor.Commands;

namespace Application.Modules.RootCauseFactor.Handlers
{
    public class DeleteRootCauseFactorHandler(IRootCauseFactor context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteRootCauseFactorCommand, bool>
    {
        private readonly IRootCauseFactor _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteRootCauseFactorCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("RootCauseFactor", request.Id.ToString()!);
            var existingForAudit = await _context.GetRootCauseFactorById(request.Id);
            var deleted = await _context.DeleteRootCauseFactor(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("RootCauseFactor", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("RootCauseFactor", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
