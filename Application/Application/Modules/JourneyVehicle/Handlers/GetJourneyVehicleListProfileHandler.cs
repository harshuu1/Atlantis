using MediatR;
using Interfaces;
using Application.Modules.JourneyVehicle.Queries;
using Entities.Models.Response;

namespace Application.Modules.JourneyVehicle.Handlers
{
    public class GetJourneyVehicleListProfileHandler(IJourneyVehicle context) : IRequestHandler<GetJourneyVehicleListProfileQuery, Response>
    {
        private readonly IJourneyVehicle _context = context;

        public async Task<Response> Handle(GetJourneyVehicleListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetJourneyVehicle_JourneyVehicleListProfile(request.Request);
            return result;
        }
    }
}
