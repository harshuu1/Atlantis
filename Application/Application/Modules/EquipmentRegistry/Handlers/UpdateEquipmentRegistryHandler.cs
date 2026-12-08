using MediatR;
using Interfaces;
using Application.Modules.EquipmentRegistry.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.EquipmentRegistry.Handlers
{
    public class UpdateEquipmentRegistryHandler(IEquipmentRegistry context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateEquipmentRegistryCommand, CreationResponseModel<Int32>>
    {
        private readonly IEquipmentRegistry _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateEquipmentRegistryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("EquipmentRegistry", request.EquipmentRegistry.ID.ToString()!);
            var existingForPerms = await _context.GetEquipmentRegistryById(request.EquipmentRegistry.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.EquipmentRegistry, existingForPerms, "EquipmentRegistry");
            var result = await _context.UpdateEquipmentRegistry(request.EquipmentRegistry);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("EquipmentRegistry", request.EquipmentRegistry.ID.ToString()!, existingForPerms, request.EquipmentRegistry);
            }
            return result!;
        }
    }
}
