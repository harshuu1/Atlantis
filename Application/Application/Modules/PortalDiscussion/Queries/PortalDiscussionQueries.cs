using DTOs.PortalDiscussion;
using Entities.Models.PortalDiscussion;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PortalDiscussion.Queries
{
     public sealed record GetAllPortalDiscussionsQuery() : IRequest<IEnumerable<PortalDiscussionModel>>;
     public sealed record GetPortalDiscussionByIdQuery(Int32 Id) : IRequest<PortalDiscussionModel?>;
     public sealed record GetPortalDiscussionQuery(Request Request) : IRequest<Response>;
     public sealed record GetPortalDiscussionListProfileQuery(Request Request) : IRequest<Response>;
}
