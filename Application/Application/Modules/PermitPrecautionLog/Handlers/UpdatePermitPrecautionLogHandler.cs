using MediatR;
using Interfaces;
using Application.Modules.PermitPrecautionLog.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PermitPrecautionLog.Handlers
{
    public class UpdatePermitPrecautionLogHandler(IPermitPrecautionLog context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdatePermitPrecautionLogCommand, CreationResponseModel<Int32>>
    {
        private readonly IPermitPrecautionLog _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePermitPrecautionLogCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("PermitPrecautionLog", request.PermitPrecautionLog.ID.ToString()!);
            var existingForPerms = await _context.GetPermitPrecautionLogById(request.PermitPrecautionLog.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.PermitPrecautionLog, existingForPerms, "PermitPrecautionLog");
            var result = await _context.UpdatePermitPrecautionLog(request.PermitPrecautionLog);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("PermitPrecautionLog", request.PermitPrecautionLog.ID.ToString()!, existingForPerms, request.PermitPrecautionLog);
            }
            return result!;
        }
    }
}
