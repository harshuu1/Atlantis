using MediatR;
using Interfaces;
using Application.Modules.FoodSafetyIncident.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FoodSafetyIncident.Handlers
{
    public class UpdateFoodSafetyIncidentHandler(IFoodSafetyIncident context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateFoodSafetyIncidentCommand, CreationResponseModel<Int32>>
    {
        private readonly IFoodSafetyIncident _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFoodSafetyIncidentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("FoodSafetyIncident", request.FoodSafetyIncident.ID.ToString()!);
            var existingForPerms = await _context.GetFoodSafetyIncidentById(request.FoodSafetyIncident.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.FoodSafetyIncident, existingForPerms, "FoodSafetyIncident");
            var result = await _context.UpdateFoodSafetyIncident(request.FoodSafetyIncident);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("FoodSafetyIncident", request.FoodSafetyIncident.ID.ToString()!, existingForPerms, request.FoodSafetyIncident);
            }
            return result!;
        }
    }
}
