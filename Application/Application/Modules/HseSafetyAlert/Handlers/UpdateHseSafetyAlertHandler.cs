using MediatR;
using Interfaces;
using Application.Modules.HseSafetyAlert.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HseSafetyAlert.Handlers
{
    public class UpdateHseSafetyAlertHandler(IHseSafetyAlert context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateHseSafetyAlertCommand, CreationResponseModel<Int32>>
    {
        private readonly IHseSafetyAlert _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateHseSafetyAlertCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("HseSafetyAlert", request.HseSafetyAlert.ID.ToString()!);
            var existingForPerms = await _context.GetHseSafetyAlertById(request.HseSafetyAlert.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.HseSafetyAlert, existingForPerms, "HseSafetyAlert");
            var result = await _context.UpdateHseSafetyAlert(request.HseSafetyAlert);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("HseSafetyAlert", request.HseSafetyAlert.ID.ToString()!, existingForPerms, request.HseSafetyAlert);
            }
            return result!;
        }
    }
}
