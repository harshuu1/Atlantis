using MediatR;
using Interfaces;
using Application.Modules.JourneyVehicle.Commands;

namespace Application.Modules.JourneyVehicle.Handlers
{
    public class DeleteJourneyVehicleHandler(IJourneyVehicle context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteJourneyVehicleCommand, bool>
    {
        private readonly IJourneyVehicle _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteJourneyVehicleCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("JourneyVehicle", request.Id.ToString()!);
            var existingForAudit = await _context.GetJourneyVehicleById(request.Id);
            var deleted = await _context.DeleteJourneyVehicle(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("JourneyVehicle", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("JourneyVehicle", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
