using MediatR;
using Interfaces;
using Application.Modules.HseIncident.Queries;
using Entities.Models.Response;

namespace Application.Modules.HseIncident.Handlers
{
    public class GetHseIncidentHandler(IHseIncident context) : IRequestHandler<GetHseIncidentQuery, Response>
    {
        private readonly IHseIncident _context = context;

        public async Task<Response> Handle(GetHseIncidentQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHseIncident(request.Request);
            return result;
        }
    }
}
