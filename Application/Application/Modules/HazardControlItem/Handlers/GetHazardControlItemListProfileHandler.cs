using MediatR;
using Interfaces;
using Application.Modules.HazardControlItem.Queries;
using Entities.Models.Response;

namespace Application.Modules.HazardControlItem.Handlers
{
    public class GetHazardControlItemListProfileHandler(IHazardControlItem context) : IRequestHandler<GetHazardControlItemListProfileQuery, Response>
    {
        private readonly IHazardControlItem _context = context;

        public async Task<Response> Handle(GetHazardControlItemListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHazardControlItem_HazardControlItemListProfile(request.Request);
            return result;
        }
    }
}
