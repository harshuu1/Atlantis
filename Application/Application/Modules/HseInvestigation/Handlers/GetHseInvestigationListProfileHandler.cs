using MediatR;
using Interfaces;
using Application.Modules.HseInvestigation.Queries;
using Entities.Models.Response;

namespace Application.Modules.HseInvestigation.Handlers
{
    public class GetHseInvestigationListProfileHandler(IHseInvestigation context) : IRequestHandler<GetHseInvestigationListProfileQuery, Response>
    {
        private readonly IHseInvestigation _context = context;

        public async Task<Response> Handle(GetHseInvestigationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHseInvestigation_HseInvestigationListProfile(request.Request);
            return result;
        }
    }
}
