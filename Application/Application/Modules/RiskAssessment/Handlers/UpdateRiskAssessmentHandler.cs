using MediatR;
using Interfaces;
using Application.Modules.RiskAssessment.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.RiskAssessment.Handlers
{
    public class UpdateRiskAssessmentHandler(IRiskAssessment context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateRiskAssessmentCommand, CreationResponseModel<Int32>>
    {
        private readonly IRiskAssessment _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateRiskAssessmentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("RiskAssessment", request.RiskAssessment.ID.ToString()!);
            var existingForPerms = await _context.GetRiskAssessmentById(request.RiskAssessment.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.RiskAssessment, existingForPerms, "RiskAssessment");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.RiskAssessment, "RiskReductionPct", "ROUND(((InitialRiskScore - ResidualRiskScore) * 100.0) / MAX(1, InitialRiskScore), 2)", 2);
            var result = await _context.UpdateRiskAssessment(request.RiskAssessment);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("RiskAssessment", request.RiskAssessment.ID.ToString()!, existingForPerms, request.RiskAssessment);
            }
            return result!;
        }
    }
}
