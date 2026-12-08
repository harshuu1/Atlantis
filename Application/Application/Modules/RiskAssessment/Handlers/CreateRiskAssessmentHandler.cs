using MediatR;
using Interfaces;
using Application.Modules.RiskAssessment.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.RiskAssessment.Handlers
{
    public class CreateRiskAssessmentHandler(IRiskAssessment context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateRiskAssessmentCommand, CreationResponseModel<Int32>>
    {
        private readonly IRiskAssessment _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateRiskAssessmentCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.RiskAssessment, "RiskAssessment");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.RiskAssessment, "RiskReductionPct", "ROUND(((InitialRiskScore - ResidualRiskScore) * 100.0) / MAX(1, InitialRiskScore), 2)", 2);
            var result = await _context.CreateRiskAssessment(request.RiskAssessment);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "RiskAssessment", result.Id.ToString()!, request.RiskAssessment.CREATEDBY);
                await _auditLog.LogCreateAsync("RiskAssessment", result.Id.ToString()!, request.RiskAssessment);
            }
            return result!;
        }
    }
}
