using MediatR;
using Interfaces;
using Application.Modules.EquipmentRegistry.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.EquipmentRegistry.Handlers
{
    public class CreateEquipmentRegistryHandler(IEquipmentRegistry context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateEquipmentRegistryCommand, CreationResponseModel<Int32>>
    {
        private readonly IEquipmentRegistry _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateEquipmentRegistryCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.EquipmentRegistry, "EquipmentRegistry");
            var result = await _context.CreateEquipmentRegistry(request.EquipmentRegistry);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "EquipmentRegistry", result.Id.ToString()!, request.EquipmentRegistry.CREATEDBY);
                await _auditLog.LogCreateAsync("EquipmentRegistry", result.Id.ToString()!, request.EquipmentRegistry);
            }
            return result!;
        }
    }
}
