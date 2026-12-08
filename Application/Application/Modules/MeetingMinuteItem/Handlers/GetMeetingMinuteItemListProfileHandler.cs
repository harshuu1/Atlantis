using MediatR;
using Interfaces;
using Application.Modules.MeetingMinuteItem.Queries;
using Entities.Models.Response;

namespace Application.Modules.MeetingMinuteItem.Handlers
{
    public class GetMeetingMinuteItemListProfileHandler(IMeetingMinuteItem context) : IRequestHandler<GetMeetingMinuteItemListProfileQuery, Response>
    {
        private readonly IMeetingMinuteItem _context = context;

        public async Task<Response> Handle(GetMeetingMinuteItemListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetMeetingMinuteItem_MeetingMinuteItemListProfile(request.Request);
            return result;
        }
    }
}
