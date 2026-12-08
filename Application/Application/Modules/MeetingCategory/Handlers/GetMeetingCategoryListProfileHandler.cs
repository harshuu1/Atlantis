using MediatR;
using Interfaces;
using Application.Modules.MeetingCategory.Queries;
using Entities.Models.Response;

namespace Application.Modules.MeetingCategory.Handlers
{
    public class GetMeetingCategoryListProfileHandler(IMeetingCategory context) : IRequestHandler<GetMeetingCategoryListProfileQuery, Response>
    {
        private readonly IMeetingCategory _context = context;

        public async Task<Response> Handle(GetMeetingCategoryListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetMeetingCategory_MeetingCategoryListProfile(request.Request);
            return result;
        }
    }
}
