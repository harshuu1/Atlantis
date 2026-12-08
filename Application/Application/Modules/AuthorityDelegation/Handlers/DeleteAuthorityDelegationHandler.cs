using MediatR;
using Interfaces;
using Application.Modules.AuthorityDelegation.Commands;

namespace Application.Modules.AuthorityDelegation.Handlers
{
    public class DeleteAuthorityDelegationHandler(IAuthorityDelegation context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteAuthorityDelegationCommand, bool>
    {
        private readonly IAuthorityDelegation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteAuthorityDelegationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("AuthorityDelegation", request.Id.ToString()!);
            var existingForAudit = await _context.GetAuthorityDelegationById(request.Id);
            var deleted = await _context.DeleteAuthorityDelegation(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("AuthorityDelegation", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("AuthorityDelegation", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
