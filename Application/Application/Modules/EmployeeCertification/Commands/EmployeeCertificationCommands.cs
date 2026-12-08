using Entities.Models.EmployeeCertification;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.EmployeeCertification.CardView;

namespace Application.Modules.EmployeeCertification.Commands
{
     public sealed record CreateEmployeeCertificationCommand(EmployeeCertificationModel EmployeeCertification) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateEmployeeCertificationCommand(EmployeeCertificationModel EmployeeCertification) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteEmployeeCertificationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateEmployeeCertificationFormCommand(EmployeeCertificationCardViewProfileDTO employeecertification) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateEmployeeCertificationFormCommand(EmployeeCertificationCardViewProfileDTO employeecertification) : IRequest<CreationResponseModel<Int32>>;
}
