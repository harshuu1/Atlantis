using MediatR;
using Interfaces;
using Application.Modules.HseIncident.Queries;
using Entities.Models.Response;

namespace Application.Modules.HseIncident.Handlers
{
    public class GetHseIncidentListProfileHandler(IHseIncident context) : IRequestHandler<GetHseIncidentListProfileQuery, Response>
    {
        private readonly IHseIncident _context = context;

        public async Task<Response> Handle(GetHseIncidentListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetHseIncident_HseIncidentListProfile(request.Request);
            return result;
        }
    }
}
