using MediatR;
using Interfaces;
using Application.Modules.FscMealTrace.Commands;

namespace Application.Modules.FscMealTrace.Handlers
{
    public class DeleteFscMealTraceHandler(IFscMealTrace context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteFscMealTraceCommand, bool>
    {
        private readonly IFscMealTrace _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteFscMealTraceCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("FscMealTrace", request.Id.ToString()!);
            var existingForAudit = await _context.GetFscMealTraceById(request.Id);
            var deleted = await _context.DeleteFscMealTrace(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("FscMealTrace", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("FscMealTrace", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
