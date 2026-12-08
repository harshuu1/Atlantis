using MediatR;
using Interfaces;
using DTOs.Employee;
using Application.Modules.Employee.Queries;
using Entities.Models.Employee;

namespace Application.Modules.Employee.Handlers
{
    public class GetEmployeeByIdHandler(IEmployee context, IFieldPermission fieldPermission) : IRequestHandler<GetEmployeeByIdQuery, EmployeeModel?>
    {
        private readonly IEmployee _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<EmployeeModel?> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetEmployeeById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "Employee");
            return item;
        }
    }
}
