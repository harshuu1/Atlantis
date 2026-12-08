using MediatR;
using Interfaces;
using Application.Modules.JourneyPlan.Commands;

namespace Application.Modules.JourneyPlan.Handlers
{
    public class DeleteJourneyPlanHandler(IJourneyPlan context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteJourneyPlanCommand, bool>
    {
        private readonly IJourneyPlan _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteJourneyPlanCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("JourneyPlan", request.Id.ToString()!);
            var existingForAudit = await _context.GetJourneyPlanById(request.Id);
            var deleted = await _context.DeleteJourneyPlan(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("JourneyPlan", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("JourneyPlan", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
