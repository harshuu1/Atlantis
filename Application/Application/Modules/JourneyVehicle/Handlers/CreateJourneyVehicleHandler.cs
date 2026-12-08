using MediatR;
using Interfaces;
using Application.Modules.JourneyVehicle.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.JourneyVehicle.Handlers
{
    public class CreateJourneyVehicleHandler(IJourneyVehicle context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateJourneyVehicleCommand, CreationResponseModel<Int32>>
    {
        private readonly IJourneyVehicle _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateJourneyVehicleCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.JourneyVehicle, "JourneyVehicle");
            var result = await _context.CreateJourneyVehicle(request.JourneyVehicle);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "JourneyVehicle", result.Id.ToString()!, request.JourneyVehicle.CREATEDBY);
                await _auditLog.LogCreateAsync("JourneyVehicle", result.Id.ToString()!, request.JourneyVehicle);
            }
            return result!;
        }
    }
}
