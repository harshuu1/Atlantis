using MediatR;
using Interfaces;
using Application.Modules.CompanyEntity.Commands;

namespace Application.Modules.CompanyEntity.Handlers
{
    public class DeleteCompanyEntityHandler(ICompanyEntity context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteCompanyEntityCommand, bool>
    {
        private readonly ICompanyEntity _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteCompanyEntityCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("CompanyEntity", request.Id.ToString()!);
            var existingForAudit = await _context.GetCompanyEntityById(request.Id);
            var deleted = await _context.DeleteCompanyEntity(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("CompanyEntity", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("CompanyEntity", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
