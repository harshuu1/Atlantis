using MediatR;
using Interfaces;
using Application.Modules.ActionItem.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ActionItem.Handlers
{
    public class CreateActionItemHandler(IActionItem context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateActionItemCommand, CreationResponseModel<Int32>>
    {
        private readonly IActionItem _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateActionItemCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ActionItem, "ActionItem");
            var result = await _context.CreateActionItem(request.ActionItem);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ActionItem", result.Id.ToString()!, request.ActionItem.CREATEDBY);
                await _auditLog.LogCreateAsync("ActionItem", result.Id.ToString()!, request.ActionItem);
            }
            return result!;
        }
    }
}
