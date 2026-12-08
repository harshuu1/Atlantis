using MediatR;
using Interfaces;
using Application.Modules.ChecklistQuestion.Commands;

namespace Application.Modules.ChecklistQuestion.Handlers
{
    public class DeleteChecklistQuestionHandler(IChecklistQuestion context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteChecklistQuestionCommand, bool>
    {
        private readonly IChecklistQuestion _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteChecklistQuestionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ChecklistQuestion", request.Id.ToString()!);
            var existingForAudit = await _context.GetChecklistQuestionById(request.Id);
            var deleted = await _context.DeleteChecklistQuestion(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ChecklistQuestion", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ChecklistQuestion", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
