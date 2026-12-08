using MediatR;
using Interfaces;
using Application.Modules.ActionItem.Queries;
using Entities.Models.Response;

namespace Application.Modules.ActionItem.Handlers
{
    public class GetActionItemListProfileHandler(IActionItem context) : IRequestHandler<GetActionItemListProfileQuery, Response>
    {
        private readonly IActionItem _context = context;

        public async Task<Response> Handle(GetActionItemListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetActionItem_ActionItemListProfile(request.Request);
            return result;
        }
    }
}
