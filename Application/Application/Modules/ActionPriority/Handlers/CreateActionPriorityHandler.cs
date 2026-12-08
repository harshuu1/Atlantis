using MediatR;
using Interfaces;
using Application.Modules.ActionPriority.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ActionPriority.Handlers
{
    public class CreateActionPriorityHandler(IActionPriority context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateActionPriorityCommand, CreationResponseModel<Int32>>
    {
        private readonly IActionPriority _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateActionPriorityCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ActionPriority, "ActionPriority");
            var result = await _context.CreateActionPriority(request.ActionPriority);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ActionPriority", result.Id.ToString()!, request.ActionPriority.CREATEDBY);
                await _auditLog.LogCreateAsync("ActionPriority", result.Id.ToString()!, request.ActionPriority);
            }
            return result!;
        }
    }
}
