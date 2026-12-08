using MediatR;
using Interfaces;
using Entities.Models.Employee;
using Application.Modules.Employee.Queries;

namespace Application.Modules.Employee.Handlers
{
    public class GetAllEmployeesHandler(IEmployee context, IFieldPermission fieldPermission) : IRequestHandler<GetAllEmployeesQuery, IEnumerable<EmployeeModel>>
    {
        private readonly IEmployee _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<EmployeeModel>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllEmployee()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "Employee");
            return items;
        }
    }
}
