using MediatR;
using Interfaces;
using Application.Modules.EquipmentCategory.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.EquipmentCategory.Handlers
{
    public class CreateEquipmentCategoryHandler(IEquipmentCategory context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateEquipmentCategoryCommand, CreationResponseModel<Int32>>
    {
        private readonly IEquipmentCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateEquipmentCategoryCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.EquipmentCategory, "EquipmentCategory");
            var result = await _context.CreateEquipmentCategory(request.EquipmentCategory);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "EquipmentCategory", result.Id.ToString()!, request.EquipmentCategory.CREATEDBY);
                await _auditLog.LogCreateAsync("EquipmentCategory", result.Id.ToString()!, request.EquipmentCategory);
            }
            return result!;
        }
    }
}
