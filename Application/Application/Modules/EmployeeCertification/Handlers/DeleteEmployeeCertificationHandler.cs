using MediatR;
using Interfaces;
using Application.Modules.EmployeeCertification.Commands;

namespace Application.Modules.EmployeeCertification.Handlers
{
    public class DeleteEmployeeCertificationHandler(IEmployeeCertification context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteEmployeeCertificationCommand, bool>
    {
        private readonly IEmployeeCertification _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteEmployeeCertificationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("EmployeeCertification", request.Id.ToString()!);
            var existingForAudit = await _context.GetEmployeeCertificationById(request.Id);
            var deleted = await _context.DeleteEmployeeCertification(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("EmployeeCertification", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("EmployeeCertification", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
