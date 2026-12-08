using MediatR;
using Interfaces;
using Application.Modules.ActionItem.Queries;
using Entities.Models.Response;

namespace Application.Modules.ActionItem.Handlers
{
    public class GetActionItemHandler(IActionItem context) : IRequestHandler<GetActionItemQuery, Response>
    {
        private readonly IActionItem _context = context;

        public async Task<Response> Handle(GetActionItemQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetActionItem(request.Request);
            return result;
        }
    }
}
