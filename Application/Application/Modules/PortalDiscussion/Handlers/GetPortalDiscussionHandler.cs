using MediatR;
using Interfaces;
using Application.Modules.PortalDiscussion.Queries;
using Entities.Models.Response;

namespace Application.Modules.PortalDiscussion.Handlers
{
    public class GetPortalDiscussionHandler(IPortalDiscussion context) : IRequestHandler<GetPortalDiscussionQuery, Response>
    {
        private readonly IPortalDiscussion _context = context;

        public async Task<Response> Handle(GetPortalDiscussionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetPortalDiscussion(request.Request);
            return result;
        }
    }
}
