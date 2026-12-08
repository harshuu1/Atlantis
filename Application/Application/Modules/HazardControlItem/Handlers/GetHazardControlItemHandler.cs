using MediatR;
using Interfaces;
using Application.Modules.HazardControlItem.Queries;
using Entities.Models.Response;

namespace Application.Modules.HazardControlItem.Handlers
{
    public class GetHazardControlItemHandler(IHazardControlItem context) : IRequestHandler<GetHazardControlItemQuery, Response>
    {
        private readonly IHazardControlItem _context = context;

        public async Task<Response> Handle(GetHazardControlItemQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHazardControlItem(request.Request);
            return result;
        }
    }
}
