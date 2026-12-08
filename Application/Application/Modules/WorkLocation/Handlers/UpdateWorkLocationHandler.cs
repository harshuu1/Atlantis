using MediatR;
using Interfaces;
using Application.Modules.WorkLocation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.WorkLocation.Handlers
{
    public class UpdateWorkLocationHandler(IWorkLocation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateWorkLocationCommand, CreationResponseModel<Int32>>
    {
        private readonly IWorkLocation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateWorkLocationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("WorkLocation", request.WorkLocation.ID.ToString()!);
            var existingForPerms = await _context.GetWorkLocationById(request.WorkLocation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.WorkLocation, existingForPerms, "WorkLocation");
            var result = await _context.UpdateWorkLocation(request.WorkLocation);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("WorkLocation", request.WorkLocation.ID.ToString()!, existingForPerms, request.WorkLocation);
            }
            return result!;
        }
    }
}
