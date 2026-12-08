using MediatR;
using Interfaces;
using Application.Modules.PortalDiscussion.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PortalDiscussion.Handlers
{
    public class UpdatePortalDiscussionHandler(IPortalDiscussion context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdatePortalDiscussionCommand, CreationResponseModel<Int32>>
    {
        private readonly IPortalDiscussion _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdatePortalDiscussionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("PortalDiscussion", request.PortalDiscussion.ID.ToString()!);
            var existingForPerms = await _context.GetPortalDiscussionById(request.PortalDiscussion.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.PortalDiscussion, existingForPerms, "PortalDiscussion");
            var result = await _context.UpdatePortalDiscussion(request.PortalDiscussion);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("PortalDiscussion", request.PortalDiscussion.ID.ToString()!, existingForPerms, request.PortalDiscussion);
            }
            return result!;
        }
    }
}
