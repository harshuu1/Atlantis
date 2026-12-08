using MediatR;
using Interfaces;
using Application.Modules.ComplianceExecution.Commands;

namespace Application.Modules.ComplianceExecution.Handlers
{
    public class DeleteComplianceExecutionHandler(IComplianceExecution context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteComplianceExecutionCommand, bool>
    {
        private readonly IComplianceExecution _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteComplianceExecutionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ComplianceExecution", request.Id.ToString()!);
            var existingForAudit = await _context.GetComplianceExecutionById(request.Id);
            var deleted = await _context.DeleteComplianceExecution(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ComplianceExecution", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ComplianceExecution", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
