using MediatR;
using Interfaces;
using Application.Modules.MeetingMinuteItem.Commands;

namespace Application.Modules.MeetingMinuteItem.Handlers
{
    public class DeleteMeetingMinuteItemHandler(IMeetingMinuteItem context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteMeetingMinuteItemCommand, bool>
    {
        private readonly IMeetingMinuteItem _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteMeetingMinuteItemCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("MeetingMinuteItem", request.Id.ToString()!);
            var existingForAudit = await _context.GetMeetingMinuteItemById(request.Id);
            var deleted = await _context.DeleteMeetingMinuteItem(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("MeetingMinuteItem", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("MeetingMinuteItem", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
