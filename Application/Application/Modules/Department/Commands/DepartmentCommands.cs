using Entities.Models.Department;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.Department.CardView;

namespace Application.Modules.Department.Commands
{
     public sealed record CreateDepartmentCommand(DepartmentModel Department) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateDepartmentCommand(DepartmentModel Department) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteDepartmentCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateDepartmentMasterFormCommand(DepartmentCardViewProfileDTO department) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateDepartmentMasterFormCommand(DepartmentCardViewProfileDTO department) : IRequest<CreationResponseModel<Int32>>;
}
