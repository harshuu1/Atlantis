using MediatR;
using Interfaces;
using Application.Modules.EquipmentCategory.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.EquipmentCategory.Handlers
{
    public class UpdateEquipmentCategoryHandler(IEquipmentCategory context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateEquipmentCategoryCommand, CreationResponseModel<Int32>>
    {
        private readonly IEquipmentCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateEquipmentCategoryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("EquipmentCategory", request.EquipmentCategory.ID.ToString()!);
            var existingForPerms = await _context.GetEquipmentCategoryById(request.EquipmentCategory.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.EquipmentCategory, existingForPerms, "EquipmentCategory");
            var result = await _context.UpdateEquipmentCategory(request.EquipmentCategory);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("EquipmentCategory", request.EquipmentCategory.ID.ToString()!, existingForPerms, request.EquipmentCategory);
            }
            return result!;
        }
    }
}
