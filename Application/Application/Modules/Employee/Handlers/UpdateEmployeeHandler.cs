using MediatR;
using Interfaces;
using Application.Modules.Employee.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.Employee.Handlers
{
    public class UpdateEmployeeHandler(IEmployee context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateEmployeeCommand, CreationResponseModel<Int32>>
    {
        private readonly IEmployee _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("Employee", request.Employee.ID.ToString()!);
            var existingForPerms = await _context.GetEmployeeById(request.Employee.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.Employee, existingForPerms, "Employee");
            var result = await _context.UpdateEmployee(request.Employee);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("Employee", request.Employee.ID.ToString()!, existingForPerms, request.Employee);
            }
            return result!;
        }
    }
}
