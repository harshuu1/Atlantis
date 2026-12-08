using DTOs.EmployeeCertification;
using Entities.Models.EmployeeCertification;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.EmployeeCertification.Queries
{
     public sealed record GetAllEmployeeCertificationsQuery() : IRequest<IEnumerable<EmployeeCertificationModel>>;
     public sealed record GetEmployeeCertificationByIdQuery(Int32 Id) : IRequest<EmployeeCertificationModel?>;
     public sealed record GetEmployeeCertificationQuery(Request Request) : IRequest<Response>;
     public sealed record GetEmployeeCertificationListProfileQuery(Request Request) : IRequest<Response>;
}
