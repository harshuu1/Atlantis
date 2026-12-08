using MediatR;
using Interfaces;
using Application.Modules.ActionPriority.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ActionPriority.Handlers
{
    public class UpdateActionPriorityHandler(IActionPriority context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateActionPriorityCommand, CreationResponseModel<Int32>>
    {
        private readonly IActionPriority _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateActionPriorityCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ActionPriority", request.ActionPriority.ID.ToString()!);
            var existingForPerms = await _context.GetActionPriorityById(request.ActionPriority.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ActionPriority, existingForPerms, "ActionPriority");
            var result = await _context.UpdateActionPriority(request.ActionPriority);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ActionPriority", request.ActionPriority.ID.ToString()!, existingForPerms, request.ActionPriority);
            }
            return result!;
        }
    }
}
