using MediatR;
using Interfaces;
using Application.Modules.SafeTrackObservation.Queries;
using Entities.Models.Response;

namespace Application.Modules.SafeTrackObservation.Handlers
{
    public class GetSafeTrackObservationHandler(ISafeTrackObservation context) : IRequestHandler<GetSafeTrackObservationQuery, Response>
    {
        private readonly ISafeTrackObservation _context = context;

        public async Task<Response> Handle(GetSafeTrackObservationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetSafeTrackObservation(request.Request);
            return result;
        }
    }
}
