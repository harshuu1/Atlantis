using MediatR;
using Interfaces;
using Application.Modules.EquipmentRegistry.Commands;

namespace Application.Modules.EquipmentRegistry.Handlers
{
    public class DeleteEquipmentRegistryHandler(IEquipmentRegistry context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteEquipmentRegistryCommand, bool>
    {
        private readonly IEquipmentRegistry _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteEquipmentRegistryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("EquipmentRegistry", request.Id.ToString()!);
            var existingForAudit = await _context.GetEquipmentRegistryById(request.Id);
            var deleted = await _context.DeleteEquipmentRegistry(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("EquipmentRegistry", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("EquipmentRegistry", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
