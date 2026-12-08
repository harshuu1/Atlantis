using MediatR;
using Interfaces;
using Application.Modules.CrewShift.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.CrewShift.Handlers
{
    public class UpdateCrewShiftHandler(ICrewShift context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateCrewShiftCommand, CreationResponseModel<Int32>>
    {
        private readonly ICrewShift _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCrewShiftCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("CrewShift", request.CrewShift.ID.ToString()!);
            var existingForPerms = await _context.GetCrewShiftById(request.CrewShift.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.CrewShift, existingForPerms, "CrewShift");
            var result = await _context.UpdateCrewShift(request.CrewShift);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("CrewShift", request.CrewShift.ID.ToString()!, existingForPerms, request.CrewShift);
            }
            return result!;
        }
    }
}
