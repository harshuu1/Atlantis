using MediatR;
using Interfaces;
using Application.Modules.SafetyMeeting.Queries;
using Entities.Models.Response;

namespace Application.Modules.SafetyMeeting.Handlers
{
    public class GetSafetyMeetingListProfileHandler(ISafetyMeeting context) : IRequestHandler<GetSafetyMeetingListProfileQuery, Response>
    {
        private readonly ISafetyMeeting _context = context;

        public async Task<Response> Handle(GetSafetyMeetingListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetSafetyMeeting_SafetyMeetingListProfile(request.Request);
            return result;
        }
    }
}
