using MediatR;
using Interfaces;
using Application.Modules.PortalDiscussion.Queries;
using Entities.Models.Response;

namespace Application.Modules.PortalDiscussion.Handlers
{
    public class GetPortalDiscussionListProfileHandler(IPortalDiscussion context) : IRequestHandler<GetPortalDiscussionListProfileQuery, Response>
    {
        private readonly IPortalDiscussion _context = context;

        public async Task<Response> Handle(GetPortalDiscussionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPortalDiscussion_PortalDiscussionListProfile(request.Request);
            return result;
        }
    }
}
