using MediatR;
using Interfaces;
using Application.Modules.ActionPriority.Queries;
using Entities.Models.Response;

namespace Application.Modules.ActionPriority.Handlers
{
    public class GetActionPriorityHandler(IActionPriority context) : IRequestHandler<GetActionPriorityQuery, Response>
    {
        private readonly IActionPriority _context = context;

        public async Task<Response> Handle(GetActionPriorityQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetActionPriority(request.Request);
            return result;
        }
    }
}
