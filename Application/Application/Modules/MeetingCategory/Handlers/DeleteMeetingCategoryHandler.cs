using MediatR;
using Interfaces;
using Application.Modules.MeetingCategory.Commands;

namespace Application.Modules.MeetingCategory.Handlers
{
    public class DeleteMeetingCategoryHandler(IMeetingCategory context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteMeetingCategoryCommand, bool>
    {
        private readonly IMeetingCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteMeetingCategoryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("MeetingCategory", request.Id.ToString()!);
            var existingForAudit = await _context.GetMeetingCategoryById(request.Id);
            var deleted = await _context.DeleteMeetingCategory(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("MeetingCategory", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("MeetingCategory", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
