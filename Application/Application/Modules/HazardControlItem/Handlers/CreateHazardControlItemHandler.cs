using MediatR;
using Interfaces;
using Application.Modules.HazardControlItem.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HazardControlItem.Handlers
{
    public class CreateHazardControlItemHandler(IHazardControlItem context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateHazardControlItemCommand, CreationResponseModel<Int32>>
    {
        private readonly IHazardControlItem _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateHazardControlItemCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.HazardControlItem, "HazardControlItem");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.HazardControlItem, "InitialRiskRating", "InitialLikelihood * InitialSeverity", null);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.HazardControlItem, "ResidualRiskRating", "ResidualLikelihood * ResidualSeverity", null);
            var result = await _context.CreateHazardControlItem(request.HazardControlItem);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "HazardControlItem", result.Id.ToString()!, request.HazardControlItem.CREATEDBY);
                await _auditLog.LogCreateAsync("HazardControlItem", result.Id.ToString()!, request.HazardControlItem);
            }
            return result!;
        }
    }
}
