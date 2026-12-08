using MediatR;
using Interfaces;
using Application.Modules.HseIncident.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HseIncident.Handlers
{
    public class UpdateHseIncidentHandler(IHseIncident context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateHseIncidentCommand, CreationResponseModel<Int32>>
    {
        private readonly IHseIncident _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHseIncidentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("HseIncident", request.HseIncident.ID.ToString()!);
            var existingForPerms = await _context.GetHseIncidentById(request.HseIncident.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.HseIncident, existingForPerms, "HseIncident");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.HseIncident, "CalculatedRiskScore", "SeverityLevel * LikelihoodLevel", null);
            var result = await _context.UpdateHseIncident(request.HseIncident);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("HseIncident", request.HseIncident.ID.ToString()!, existingForPerms, request.HseIncident);
            }
            return result!;
        }
    }
}
