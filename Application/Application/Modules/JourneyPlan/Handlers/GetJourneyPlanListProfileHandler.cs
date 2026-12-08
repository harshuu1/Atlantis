using MediatR;
using Interfaces;
using Application.Modules.JourneyPlan.Queries;
using Entities.Models.Response;

namespace Application.Modules.JourneyPlan.Handlers
{
    public class GetJourneyPlanListProfileHandler(IJourneyPlan context) : IRequestHandler<GetJourneyPlanListProfileQuery, Response>
    {
        private readonly IJourneyPlan _context = context;

        public async Task<Response> Handle(GetJourneyPlanListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetJourneyPlan_JourneyPlanListProfile(request.Request);
            return result;
        }
    }
}
