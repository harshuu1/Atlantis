using MediatR;
using Interfaces;
using Application.Modules.ControlledLibraryDoc.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ControlledLibraryDoc.Handlers
{
    public class UpdateControlledLibraryDocHandler(IControlledLibraryDoc context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateControlledLibraryDocCommand, CreationResponseModel<Int32>>
    {
        private readonly IControlledLibraryDoc _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateControlledLibraryDocCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ControlledLibraryDoc", request.ControlledLibraryDoc.ID.ToString()!);
            var existingForPerms = await _context.GetControlledLibraryDocById(request.ControlledLibraryDoc.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ControlledLibraryDoc, existingForPerms, "ControlledLibraryDoc");
            var result = await _context.UpdateControlledLibraryDoc(request.ControlledLibraryDoc);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ControlledLibraryDoc", request.ControlledLibraryDoc.ID.ToString()!, existingForPerms, request.ControlledLibraryDoc);
            }
            return result!;
        }
    }
}
