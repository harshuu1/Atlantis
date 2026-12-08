using MediatR;
using Interfaces;
using Application.Modules.JourneyVehicle.Queries;
using Entities.Models.Response;

namespace Application.Modules.JourneyVehicle.Handlers
{
    public class GetJourneyVehicleHandler(IJourneyVehicle context) : IRequestHandler<GetJourneyVehicleQuery, Response>
    {
        private readonly IJourneyVehicle _context = context;

        public async Task<Response> Handle(GetJourneyVehicleQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetJourneyVehicle(request.Request);
            return result;
        }
    }
}
