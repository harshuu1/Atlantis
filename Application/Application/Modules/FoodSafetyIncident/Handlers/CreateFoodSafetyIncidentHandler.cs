using MediatR;
using Interfaces;
using Application.Modules.FoodSafetyIncident.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FoodSafetyIncident.Handlers
{
    public class CreateFoodSafetyIncidentHandler(IFoodSafetyIncident context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateFoodSafetyIncidentCommand, CreationResponseModel<Int32>>
    {
        private readonly IFoodSafetyIncident _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateFoodSafetyIncidentCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.FoodSafetyIncident, "FoodSafetyIncident");
            var result = await _context.CreateFoodSafetyIncident(request.FoodSafetyIncident);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "FoodSafetyIncident", result.Id.ToString()!, request.FoodSafetyIncident.CREATEDBY);
                await _auditLog.LogCreateAsync("FoodSafetyIncident", result.Id.ToString()!, request.FoodSafetyIncident);
            }
            return result!;
        }
    }
}
