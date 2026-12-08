using DTOs.Employee;
using Entities.Models.Employee;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.Employee.Queries
{
     public sealed record GetAllEmployeesQuery() : IRequest<IEnumerable<EmployeeModel>>;
     public sealed record GetEmployeeByIdQuery(Int32 Id) : IRequest<EmployeeModel?>;
     public sealed record GetEmployeeQuery(Request Request) : IRequest<Response>;
     public sealed record GetEmployeeListProfileQuery(Request Request) : IRequest<Response>;
}
