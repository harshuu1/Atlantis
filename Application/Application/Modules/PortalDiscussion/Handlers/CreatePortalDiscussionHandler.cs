using MediatR;
using Interfaces;
using Application.Modules.PortalDiscussion.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PortalDiscussion.Handlers
{
    public class CreatePortalDiscussionHandler(IPortalDiscussion context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreatePortalDiscussionCommand, CreationResponseModel<Int32>>
    {
        private readonly IPortalDiscussion _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreatePortalDiscussionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.PortalDiscussion, "PortalDiscussion");
            var result = await _context.CreatePortalDiscussion(request.PortalDiscussion);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "PortalDiscussion", result.Id.ToString()!, request.PortalDiscussion.CREATEDBY);
                await _auditLog.LogCreateAsync("PortalDiscussion", result.Id.ToString()!, request.PortalDiscussion);
            }
            return result!;
        }
    }
}
