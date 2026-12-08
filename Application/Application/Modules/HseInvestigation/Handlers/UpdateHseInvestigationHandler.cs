using MediatR;
using Interfaces;
using Application.Modules.HseInvestigation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HseInvestigation.Handlers
{
    public class UpdateHseInvestigationHandler(IHseInvestigation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateHseInvestigationCommand, CreationResponseModel<Int32>>
    {
        private readonly IHseInvestigation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHseInvestigationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("HseInvestigation", request.HseInvestigation.ID.ToString()!);
            var existingForPerms = await _context.GetHseInvestigationById(request.HseInvestigation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.HseInvestigation, existingForPerms, "HseInvestigation");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.HseInvestigation, "InvestigationRiskScore", "ProbabilityRating * PotentialSeverity", null);
            var result = await _context.UpdateHseInvestigation(request.HseInvestigation);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("HseInvestigation", request.HseInvestigation.ID.ToString()!, existingForPerms, request.HseInvestigation);
            }
            return result!;
        }
    }
}
