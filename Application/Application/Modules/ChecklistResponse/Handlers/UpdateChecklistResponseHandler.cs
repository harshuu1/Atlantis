using MediatR;
using Interfaces;
using Application.Modules.ChecklistResponse.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ChecklistResponse.Handlers
{
    public class UpdateChecklistResponseHandler(IChecklistResponse context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateChecklistResponseCommand, CreationResponseModel<Int32>>
    {
        private readonly IChecklistResponse _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateChecklistResponseCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ChecklistResponse", request.ChecklistResponse.ID.ToString()!);
            var existingForPerms = await _context.GetChecklistResponseById(request.ChecklistResponse.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ChecklistResponse, existingForPerms, "ChecklistResponse");
            var result = await _context.UpdateChecklistResponse(request.ChecklistResponse);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ChecklistResponse", request.ChecklistResponse.ID.ToString()!, existingForPerms, request.ChecklistResponse);
            }
            return result!;
        }
    }
}
