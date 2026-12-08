using MediatR;
using Interfaces;
using Application.Modules.ComplianceTemplate.Commands;

namespace Application.Modules.ComplianceTemplate.Handlers
{
    public class DeleteComplianceTemplateHandler(IComplianceTemplate context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteComplianceTemplateCommand, bool>
    {
        private readonly IComplianceTemplate _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteComplianceTemplateCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ComplianceTemplate", request.Id.ToString()!);
            var existingForAudit = await _context.GetComplianceTemplateById(request.Id);
            var deleted = await _context.DeleteComplianceTemplate(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ComplianceTemplate", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ComplianceTemplate", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
