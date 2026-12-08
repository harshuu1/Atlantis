using MediatR;
using Interfaces;
using Application.Modules.NonConformance.Commands;

namespace Application.Modules.NonConformance.Handlers
{
    public class DeleteNonConformanceHandler(INonConformance context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteNonConformanceCommand, bool>
    {
        private readonly INonConformance _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteNonConformanceCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("NonConformance", request.Id.ToString()!);
            var existingForAudit = await _context.GetNonConformanceById(request.Id);
            var deleted = await _context.DeleteNonConformance(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("NonConformance", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("NonConformance", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
