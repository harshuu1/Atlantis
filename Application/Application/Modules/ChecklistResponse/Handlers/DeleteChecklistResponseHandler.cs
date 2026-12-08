using MediatR;
using Interfaces;
using Application.Modules.ChecklistResponse.Commands;

namespace Application.Modules.ChecklistResponse.Handlers
{
    public class DeleteChecklistResponseHandler(IChecklistResponse context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteChecklistResponseCommand, bool>
    {
        private readonly IChecklistResponse _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteChecklistResponseCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ChecklistResponse", request.Id.ToString()!);
            var existingForAudit = await _context.GetChecklistResponseById(request.Id);
            var deleted = await _context.DeleteChecklistResponse(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ChecklistResponse", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ChecklistResponse", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
