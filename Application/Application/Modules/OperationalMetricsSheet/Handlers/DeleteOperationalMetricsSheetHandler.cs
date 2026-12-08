using MediatR;
using Interfaces;
using Application.Modules.OperationalMetricsSheet.Commands;

namespace Application.Modules.OperationalMetricsSheet.Handlers
{
    public class DeleteOperationalMetricsSheetHandler(IOperationalMetricsSheet context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteOperationalMetricsSheetCommand, bool>
    {
        private readonly IOperationalMetricsSheet _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteOperationalMetricsSheetCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("OperationalMetricsSheet", request.Id.ToString()!);
            var existingForAudit = await _context.GetOperationalMetricsSheetById(request.Id);
            var deleted = await _context.DeleteOperationalMetricsSheet(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("OperationalMetricsSheet", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("OperationalMetricsSheet", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
