using MediatR;
using Interfaces;
using Application.Modules.MeetingMinuteItem.Queries;
using Entities.Models.Response;

namespace Application.Modules.MeetingMinuteItem.Handlers
{
    public class GetMeetingMinuteItemHandler(IMeetingMinuteItem context) : IRequestHandler<GetMeetingMinuteItemQuery, Response>
    {
        private readonly IMeetingMinuteItem _context = context;

        public async Task<Response> Handle(GetMeetingMinuteItemQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetMeetingMinuteItem(request.Request);
            return result;
        }
    }
}
