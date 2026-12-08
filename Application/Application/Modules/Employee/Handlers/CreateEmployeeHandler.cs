using MediatR;
using Interfaces;
using Application.Modules.Employee.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.Employee.Handlers
{
    public class CreateEmployeeHandler(IEmployee context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateEmployeeCommand, CreationResponseModel<Int32>>
    {
        private readonly IEmployee _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.Employee, "Employee");
            var result = await _context.CreateEmployee(request.Employee);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "Employee", result.Id.ToString()!, request.Employee.CREATEDBY);
                await _auditLog.LogCreateAsync("Employee", result.Id.ToString()!, request.Employee);
            }
            return result!;
        }
    }
}
