using DTOs.RootCauseFactor;
using Entities.Models.RootCauseFactor;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.RootCauseFactor.Queries
{
     public sealed record GetAllRootCauseFactorsQuery() : IRequest<IEnumerable<RootCauseFactorModel>>;
     public sealed record GetRootCauseFactorByIdQuery(Int32 Id) : IRequest<RootCauseFactorModel?>;
     public sealed record GetRootCauseFactorQuery(Request Request) : IRequest<Response>;
     public sealed record GetRootCauseFactorListProfileQuery(Request Request) : IRequest<Response>;
}
