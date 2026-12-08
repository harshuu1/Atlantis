using MediatR;
using Interfaces;
using Application.Modules.SafeTrackObservation.Queries;
using Entities.Models.Response;

namespace Application.Modules.SafeTrackObservation.Handlers
{
    public class GetSafeTrackObservationListProfileHandler(ISafeTrackObservation context) : IRequestHandler<GetSafeTrackObservationListProfileQuery, Response>
    {
        private readonly ISafeTrackObservation _context = context;

        public async Task<Response> Handle(GetSafeTrackObservationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetSafeTrackObservation_SafeTrackObservationListProfile(request.Request);
            return result;
        }
    }
}
