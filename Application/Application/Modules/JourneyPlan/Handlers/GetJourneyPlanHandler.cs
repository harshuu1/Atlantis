using MediatR;
using Interfaces;
using Application.Modules.JourneyPlan.Queries;
using Entities.Models.Response;

namespace Application.Modules.JourneyPlan.Handlers
{
    public class GetJourneyPlanHandler(IJourneyPlan context) : IRequestHandler<GetJourneyPlanQuery, Response>
    {
        private readonly IJourneyPlan _context = context;

        public async Task<Response> Handle(GetJourneyPlanQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetJourneyPlan(request.Request);
            return result;
        }
    }
}
