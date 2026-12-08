using MediatR;
using Interfaces;
using Application.Modules.SafetyMeeting.Queries;
using Entities.Models.Response;

namespace Application.Modules.SafetyMeeting.Handlers
{
    public class GetSafetyMeetingHandler(ISafetyMeeting context) : IRequestHandler<GetSafetyMeetingQuery, Response>
    {
        private readonly ISafetyMeeting _context = context;

        public async Task<Response> Handle(GetSafetyMeetingQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetSafetyMeeting(request.Request);
            return result;
        }
    }
}
