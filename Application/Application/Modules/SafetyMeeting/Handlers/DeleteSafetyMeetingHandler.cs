using MediatR;
using Interfaces;
using Application.Modules.SafetyMeeting.Commands;

namespace Application.Modules.SafetyMeeting.Handlers
{
    public class DeleteSafetyMeetingHandler(ISafetyMeeting context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteSafetyMeetingCommand, bool>
    {
        private readonly ISafetyMeeting _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteSafetyMeetingCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("SafetyMeeting", request.Id.ToString()!);
            var existingForAudit = await _context.GetSafetyMeetingById(request.Id);
            var deleted = await _context.DeleteSafetyMeeting(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("SafetyMeeting", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("SafetyMeeting", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
