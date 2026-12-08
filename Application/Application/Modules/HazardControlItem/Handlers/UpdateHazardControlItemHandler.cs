using MediatR;
using Interfaces;
using Application.Modules.HazardControlItem.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HazardControlItem.Handlers
{
    public class UpdateHazardControlItemHandler(IHazardControlItem context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateHazardControlItemCommand, CreationResponseModel<Int32>>
    {
        private readonly IHazardControlItem _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHazardControlItemCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("HazardControlItem", request.HazardControlItem.ID.ToString()!);
            var existingForPerms = await _context.GetHazardControlItemById(request.HazardControlItem.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.HazardControlItem, existingForPerms, "HazardControlItem");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.HazardControlItem, "InitialRiskRating", "InitialLikelihood * InitialSeverity", null);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.HazardControlItem, "ResidualRiskRating", "ResidualLikelihood * ResidualSeverity", null);
            var result = await _context.UpdateHazardControlItem(request.HazardControlItem);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("HazardControlItem", request.HazardControlItem.ID.ToString()!, existingForPerms, request.HazardControlItem);
            }
            return result!;
        }
    }
}
