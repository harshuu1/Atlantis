using DTOs.OperationalSite;
using Entities.Models.OperationalSite;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.OperationalSite.Queries
{
     public sealed record GetAllOperationalSitesQuery() : IRequest<IEnumerable<OperationalSiteModel>>;
     public sealed record GetOperationalSiteByIdQuery(Int32 Id) : IRequest<OperationalSiteModel?>;
     public sealed record GetOperationalSiteQuery(Request Request) : IRequest<Response>;
     public sealed record GetOperationalSiteListProfileQuery(Request Request) : IRequest<Response>;
}
