using MediatR;
using Interfaces;
using Application.Modules.HseIncident.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HseIncident.Handlers
{
    public class CreateHseIncidentHandler(IHseIncident context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateHseIncidentCommand, CreationResponseModel<Int32>>
    {
        private readonly IHseIncident _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateHseIncidentCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.HseIncident, "HseIncident");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.HseIncident, "CalculatedRiskScore", "SeverityLevel * LikelihoodLevel", null);
            var result = await _context.CreateHseIncident(request.HseIncident);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "HseIncident", result.Id.ToString()!, request.HseIncident.CREATEDBY);
                await _auditLog.LogCreateAsync("HseIncident", result.Id.ToString()!, request.HseIncident);
            }
            return result!;
        }
    }
}
