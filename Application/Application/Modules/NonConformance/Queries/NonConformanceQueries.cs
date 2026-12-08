using DTOs.NonConformance;
using Entities.Models.NonConformance;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.NonConformance.Queries
{
     public sealed record GetAllNonConformancesQuery() : IRequest<IEnumerable<NonConformanceModel>>;
     public sealed record GetNonConformanceByIdQuery(Int32 Id) : IRequest<NonConformanceModel?>;
     public sealed record GetNonConformanceQuery(Request Request) : IRequest<Response>;
     public sealed record GetNonConformanceListProfileQuery(Request Request) : IRequest<Response>;
}
