using MediatR;
using Interfaces;
using Application.Modules.FoodSafetyIncident.Commands;

namespace Application.Modules.FoodSafetyIncident.Handlers
{
    public class DeleteFoodSafetyIncidentHandler(IFoodSafetyIncident context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteFoodSafetyIncidentCommand, bool>
    {
        private readonly IFoodSafetyIncident _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteFoodSafetyIncidentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("FoodSafetyIncident", request.Id.ToString()!);
            var existingForAudit = await _context.GetFoodSafetyIncidentById(request.Id);
            var deleted = await _context.DeleteFoodSafetyIncident(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("FoodSafetyIncident", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("FoodSafetyIncident", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
