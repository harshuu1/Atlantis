using MediatR;
using Interfaces;
using Application.Modules.HseInvestigation.Commands;

namespace Application.Modules.HseInvestigation.Handlers
{
    public class DeleteHseInvestigationHandler(IHseInvestigation context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteHseInvestigationCommand, bool>
    {
        private readonly IHseInvestigation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteHseInvestigationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("HseInvestigation", request.Id.ToString()!);
            var existingForAudit = await _context.GetHseInvestigationById(request.Id);
            var deleted = await _context.DeleteHseInvestigation(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("HseInvestigation", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("HseInvestigation", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
