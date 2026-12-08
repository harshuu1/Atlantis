using MediatR;
using Interfaces;
using Application.Modules.Employee.Commands;

namespace Application.Modules.Employee.Handlers
{
    public class DeleteEmployeeHandler(IEmployee context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteEmployeeCommand, bool>
    {
        private readonly IEmployee _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("Employee", request.Id.ToString()!);
            var existingForAudit = await _context.GetEmployeeById(request.Id);
            var deleted = await _context.DeleteEmployee(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("Employee", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("Employee", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
