using MediatR;
using Interfaces;
using Application.Modules.ActionPriority.Queries;
using Entities.Models.Response;

namespace Application.Modules.ActionPriority.Handlers
{
    public class GetActionPriorityListProfileHandler(IActionPriority context) : IRequestHandler<GetActionPriorityListProfileQuery, Response>
    {
        private readonly IActionPriority _context = context;

        public async Task<Response> Handle(GetActionPriorityListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetActionPriority_ActionPriorityListProfile(request.Request);
            return result;
        }
    }
}
