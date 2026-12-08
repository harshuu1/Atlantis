using MediatR;
using Interfaces;
using Application.Modules.HseLossDetail.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HseLossDetail.Handlers
{
    public class CreateHseLossDetailHandler(IHseLossDetail context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateHseLossDetailCommand, CreationResponseModel<Int32>>
    {
        private readonly IHseLossDetail _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateHseLossDetailCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.HseLossDetail, "HseLossDetail");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.HseLossDetail, "TotalLossCost", "QuantityLost * UnitCost", 2);
            var result = await _context.CreateHseLossDetail(request.HseLossDetail);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "HseLossDetail", result.Id.ToString()!, request.HseLossDetail.CREATEDBY);
                await _auditLog.LogCreateAsync("HseLossDetail", result.Id.ToString()!, request.HseLossDetail);
            }
            return result!;
        }
    }
}
