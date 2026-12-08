using MediatR;
using Interfaces;
using Application.Modules.HseInvestigation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HseInvestigation.Handlers
{
    public class CreateHseInvestigationHandler(IHseInvestigation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateHseInvestigationCommand, CreationResponseModel<Int32>>
    {
        private readonly IHseInvestigation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateHseInvestigationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.HseInvestigation, "HseInvestigation");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.HseInvestigation, "InvestigationRiskScore", "ProbabilityRating * PotentialSeverity", null);
            var result = await _context.CreateHseInvestigation(request.HseInvestigation);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "HseInvestigation", result.Id.ToString()!, request.HseInvestigation.CREATEDBY);
                await _auditLog.LogCreateAsync("HseInvestigation", result.Id.ToString()!, request.HseInvestigation);
            }
            return result!;
        }
    }
}
