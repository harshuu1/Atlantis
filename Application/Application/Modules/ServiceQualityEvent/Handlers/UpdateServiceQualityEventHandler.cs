using MediatR;
using Interfaces;
using Application.Modules.ServiceQualityEvent.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ServiceQualityEvent.Handlers
{
    public class UpdateServiceQualityEventHandler(IServiceQualityEvent context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateServiceQualityEventCommand, CreationResponseModel<Int32>>
    {
        private readonly IServiceQualityEvent _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateServiceQualityEventCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ServiceQualityEvent", request.ServiceQualityEvent.ID.ToString()!);
            var existingForPerms = await _context.GetServiceQualityEventById(request.ServiceQualityEvent.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ServiceQualityEvent, existingForPerms, "ServiceQualityEvent");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.ServiceQualityEvent, "EstimatedImpactCost", "NonProductiveHours * HourlyRate", 2);
            var result = await _context.UpdateServiceQualityEvent(request.ServiceQualityEvent);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ServiceQualityEvent", request.ServiceQualityEvent.ID.ToString()!, existingForPerms, request.ServiceQualityEvent);
            }
            return result!;
        }
    }
}
