using Entities.Models.PortalDiscussion;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.PortalDiscussion.CardView;

namespace Application.Modules.PortalDiscussion.Commands
{
     public sealed record CreatePortalDiscussionCommand(PortalDiscussionModel PortalDiscussion) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePortalDiscussionCommand(PortalDiscussionModel PortalDiscussion) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeletePortalDiscussionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreatePortalDiscussionFormCommand(PortalDiscussionCardViewProfileDTO portaldiscussion) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePortalDiscussionFormCommand(PortalDiscussionCardViewProfileDTO portaldiscussion) : IRequest<CreationResponseModel<Int32>>;
}
