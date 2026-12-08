using MediatR;
using Interfaces;
using Application.Modules.PermitPrecaution.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PermitPrecaution.Handlers
{
    public class UpdatePermitPrecautionHandler(IPermitPrecaution context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdatePermitPrecautionCommand, CreationResponseModel<Int32>>
    {
        private readonly IPermitPrecaution _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePermitPrecautionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("PermitPrecaution", request.PermitPrecaution.ID.ToString()!);
            var existingForPerms = await _context.GetPermitPrecautionById(request.PermitPrecaution.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.PermitPrecaution, existingForPerms, "PermitPrecaution");
            var result = await _context.UpdatePermitPrecaution(request.PermitPrecaution);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("PermitPrecaution", request.PermitPrecaution.ID.ToString()!, existingForPerms, request.PermitPrecaution);
            }
            return result!;
        }
    }
}
