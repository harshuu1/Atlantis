using MediatR;
using Interfaces;
using Application.Modules.RiskMatrixBand.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.RiskMatrixBand.Handlers
{
    public class UpdateRiskMatrixBandHandler(IRiskMatrixBand context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateRiskMatrixBandCommand, CreationResponseModel<Int32>>
    {
        private readonly IRiskMatrixBand _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateRiskMatrixBandCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("RiskMatrixBand", request.RiskMatrixBand.ID.ToString()!);
            var existingForPerms = await _context.GetRiskMatrixBandById(request.RiskMatrixBand.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.RiskMatrixBand, existingForPerms, "RiskMatrixBand");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.RiskMatrixBand, "RiskScoreValue", "SeverityValue * LikelihoodValue", null);
            var result = await _context.UpdateRiskMatrixBand(request.RiskMatrixBand);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("RiskMatrixBand", request.RiskMatrixBand.ID.ToString()!, existingForPerms, request.RiskMatrixBand);
            }
            return result!;
        }
    }
}
