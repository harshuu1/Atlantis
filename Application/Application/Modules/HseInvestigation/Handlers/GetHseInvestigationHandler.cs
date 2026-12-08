using MediatR;
using Interfaces;
using Application.Modules.HseInvestigation.Queries;
using Entities.Models.Response;

namespace Application.Modules.HseInvestigation.Handlers
{
    public class GetHseInvestigationHandler(IHseInvestigation context) : IRequestHandler<GetHseInvestigationQuery, Response>
    {
        private readonly IHseInvestigation _context = context;

        public async Task<Response> Handle(GetHseInvestigationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHseInvestigation(request.Request);
            return result;
        }
    }
}
