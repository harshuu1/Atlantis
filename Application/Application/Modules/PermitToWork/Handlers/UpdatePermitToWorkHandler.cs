using MediatR;
using Interfaces;
using Application.Modules.PermitToWork.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PermitToWork.Handlers
{
    public class UpdatePermitToWorkHandler(IPermitToWork context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdatePermitToWorkCommand, CreationResponseModel<Int32>>
    {
        private readonly IPermitToWork _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePermitToWorkCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("PermitToWork", request.PermitToWork.ID.ToString()!);
            var existingForPerms = await _context.GetPermitToWorkById(request.PermitToWork.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.PermitToWork, existingForPerms, "PermitToWork");
            var result = await _context.UpdatePermitToWork(request.PermitToWork);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("PermitToWork", request.PermitToWork.ID.ToString()!, existingForPerms, request.PermitToWork);
            }
            return result!;
        }
    }
}
