using MediatR;
using Interfaces;
using Application.Modules.FoodSafetyIncident.Queries;
using Entities.Models.Response;

namespace Application.Modules.FoodSafetyIncident.Handlers
{
    public class GetFoodSafetyIncidentHandler(IFoodSafetyIncident context) : IRequestHandler<GetFoodSafetyIncidentQuery, Response>
    {
        private readonly IFoodSafetyIncident _context = context;

        public async Task<Response> Handle(GetFoodSafetyIncidentQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetFoodSafetyIncident(request.Request);
            return result;
        }
    }
}
