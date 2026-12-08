using MediatR;
using Interfaces;
using Application.Modules.PermitTypeMaster.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PermitTypeMaster.Handlers
{
    public class UpdatePermitTypeMasterHandler(IPermitTypeMaster context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdatePermitTypeMasterCommand, CreationResponseModel<Int32>>
    {
        private readonly IPermitTypeMaster _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePermitTypeMasterCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("PermitTypeMaster", request.PermitTypeMaster.ID.ToString()!);
            var existingForPerms = await _context.GetPermitTypeMasterById(request.PermitTypeMaster.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.PermitTypeMaster, existingForPerms, "PermitTypeMaster");
            var result = await _context.UpdatePermitTypeMaster(request.PermitTypeMaster);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("PermitTypeMaster", request.PermitTypeMaster.ID.ToString()!, existingForPerms, request.PermitTypeMaster);
            }
            return result!;
        }
    }
}
