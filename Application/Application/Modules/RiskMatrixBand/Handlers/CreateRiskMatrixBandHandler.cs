using MediatR;
using Interfaces;
using Application.Modules.RiskMatrixBand.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.RiskMatrixBand.Handlers
{
    public class CreateRiskMatrixBandHandler(IRiskMatrixBand context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateRiskMatrixBandCommand, CreationResponseModel<Int32>>
    {
        private readonly IRiskMatrixBand _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateRiskMatrixBandCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.RiskMatrixBand, "RiskMatrixBand");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.RiskMatrixBand, "RiskScoreValue", "SeverityValue * LikelihoodValue", null);
            var result = await _context.CreateRiskMatrixBand(request.RiskMatrixBand);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "RiskMatrixBand", result.Id.ToString()!, request.RiskMatrixBand.CREATEDBY);
                await _auditLog.LogCreateAsync("RiskMatrixBand", result.Id.ToString()!, request.RiskMatrixBand);
            }
            return result!;
        }
    }
}
