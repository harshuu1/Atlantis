using DTOs.PermitToWork;
using Entities.Models.PermitToWork;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PermitToWork.Queries
{
     public sealed record GetAllPermitToWorksQuery() : IRequest<IEnumerable<PermitToWorkModel>>;
     public sealed record GetPermitToWorkByIdQuery(Int32 Id) : IRequest<PermitToWorkModel?>;
     public sealed record GetPermitToWorkQuery(Request Request) : IRequest<Response>;
     public sealed record GetPermitToWorkListProfileQuery(Request Request) : IRequest<Response>;
}
