using Entities.Models.Employee;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.Employee.CardView;

namespace Application.Modules.Employee.Commands
{
     public sealed record CreateEmployeeCommand(EmployeeModel Employee) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateEmployeeCommand(EmployeeModel Employee) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteEmployeeCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateEmployeeMasterFormCommand(EmployeeCardViewProfileDTO employee) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateEmployeeMasterFormCommand(EmployeeCardViewProfileDTO employee) : IRequest<CreationResponseModel<Int32>>;
}
