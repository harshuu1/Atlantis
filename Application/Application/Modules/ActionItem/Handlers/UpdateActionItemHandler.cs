using MediatR;
using Interfaces;
using Application.Modules.ActionItem.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ActionItem.Handlers
{
    public class UpdateActionItemHandler(IActionItem context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateActionItemCommand, CreationResponseModel<Int32>>
    {
        private readonly IActionItem _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateActionItemCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ActionItem", request.ActionItem.ID.ToString()!);
            var existingForPerms = await _context.GetActionItemById(request.ActionItem.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ActionItem, existingForPerms, "ActionItem");
            var result = await _context.UpdateActionItem(request.ActionItem);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ActionItem", request.ActionItem.ID.ToString()!, existingForPerms, request.ActionItem);
            }
            return result!;
        }
    }
}
