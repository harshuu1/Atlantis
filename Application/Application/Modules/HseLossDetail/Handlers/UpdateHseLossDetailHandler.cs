using MediatR;
using Interfaces;
using Application.Modules.HseLossDetail.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HseLossDetail.Handlers
{
    public class UpdateHseLossDetailHandler(IHseLossDetail context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateHseLossDetailCommand, CreationResponseModel<Int32>>
    {
        private readonly IHseLossDetail _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHseLossDetailCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("HseLossDetail", request.HseLossDetail.ID.ToString()!);
            var existingForPerms = await _context.GetHseLossDetailById(request.HseLossDetail.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.HseLossDetail, existingForPerms, "HseLossDetail");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.HseLossDetail, "TotalLossCost", "QuantityLost * UnitCost", 2);
            var result = await _context.UpdateHseLossDetail(request.HseLossDetail);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("HseLossDetail", request.HseLossDetail.ID.ToString()!, existingForPerms, request.HseLossDetail);
            }
            return result!;
        }
    }
}
