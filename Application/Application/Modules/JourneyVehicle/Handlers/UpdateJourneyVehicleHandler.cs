using MediatR;
using Interfaces;
using Application.Modules.JourneyVehicle.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.JourneyVehicle.Handlers
{
    public class UpdateJourneyVehicleHandler(IJourneyVehicle context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateJourneyVehicleCommand, CreationResponseModel<Int32>>
    {
        private readonly IJourneyVehicle _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateJourneyVehicleCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("JourneyVehicle", request.JourneyVehicle.ID.ToString()!);
            var existingForPerms = await _context.GetJourneyVehicleById(request.JourneyVehicle.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.JourneyVehicle, existingForPerms, "JourneyVehicle");
            var result = await _context.UpdateJourneyVehicle(request.JourneyVehicle);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("JourneyVehicle", request.JourneyVehicle.ID.ToString()!, existingForPerms, request.JourneyVehicle);
            }
            return result!;
        }
    }
}
