using MediatR;
using Interfaces;
using Application.Modules.ControlledLibraryDoc.Commands;

namespace Application.Modules.ControlledLibraryDoc.Handlers
{
    public class DeleteControlledLibraryDocHandler(IControlledLibraryDoc context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteControlledLibraryDocCommand, bool>
    {
        private readonly IControlledLibraryDoc _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteControlledLibraryDocCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ControlledLibraryDoc", request.Id.ToString()!);
            var existingForAudit = await _context.GetControlledLibraryDocById(request.Id);
            var deleted = await _context.DeleteControlledLibraryDoc(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ControlledLibraryDoc", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ControlledLibraryDoc", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
