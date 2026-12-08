using MediatR;
using Interfaces;
using Application.Modules.FoodSafetyIncident.Queries;
using Entities.Models.Response;

namespace Application.Modules.FoodSafetyIncident.Handlers
{
    public class GetFoodSafetyIncidentListProfileHandler(IFoodSafetyIncident context) : IRequestHandler<GetFoodSafetyIncidentListProfileQuery, Response>
    {
        private readonly IFoodSafetyIncident _context = context;

        public async Task<Response> Handle(GetFoodSafetyIncidentListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFoodSafetyIncident_FoodSafetyIncidentListProfile(request.Request);
            return result;
        }
    }
}
