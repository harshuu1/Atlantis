using DTOs.HseInvestigation;
using Entities.Models.HseInvestigation;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.HseInvestigation.Queries
{
     public sealed record GetAllHseInvestigationsQuery() : IRequest<IEnumerable<HseInvestigationModel>>;
     public sealed record GetHseInvestigationByIdQuery(Int32 Id) : IRequest<HseInvestigationModel?>;
     public sealed record GetHseInvestigationQuery(Request Request) : IRequest<Response>;
     public sealed record GetHseInvestigationListProfileQuery(Request Request) : IRequest<Response>;
}
