using MediatR;
using Interfaces;
using Application.Modules.ChangeManagement.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ChangeManagement.Handlers
{
    public class UpdateChangeManagementHandler(IChangeManagement context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateChangeManagementCommand, CreationResponseModel<Int32>>
    {
        private readonly IChangeManagement _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateChangeManagementCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ChangeManagement", request.ChangeManagement.ID.ToString()!);
            var existingForPerms = await _context.GetChangeManagementById(request.ChangeManagement.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ChangeManagement, existingForPerms, "ChangeManagement");
            var result = await _context.UpdateChangeManagement(request.ChangeManagement);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ChangeManagement", request.ChangeManagement.ID.ToString()!, existingForPerms, request.ChangeManagement);
            }
            return result!;
        }
    }
}
