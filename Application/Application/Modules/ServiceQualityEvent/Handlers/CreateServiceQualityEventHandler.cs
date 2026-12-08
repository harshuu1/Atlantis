using MediatR;
using Interfaces;
using Application.Modules.ServiceQualityEvent.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ServiceQualityEvent.Handlers
{
    public class CreateServiceQualityEventHandler(IServiceQualityEvent context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateServiceQualityEventCommand, CreationResponseModel<Int32>>
    {
        private readonly IServiceQualityEvent _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateServiceQualityEventCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ServiceQualityEvent, "ServiceQualityEvent");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.ServiceQualityEvent, "EstimatedImpactCost", "NonProductiveHours * HourlyRate", 2);
            var result = await _context.CreateServiceQualityEvent(request.ServiceQualityEvent);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ServiceQualityEvent", result.Id.ToString()!, request.ServiceQualityEvent.CREATEDBY);
                await _auditLog.LogCreateAsync("ServiceQualityEvent", result.Id.ToString()!, request.ServiceQualityEvent);
            }
            return result!;
        }
    }
}
