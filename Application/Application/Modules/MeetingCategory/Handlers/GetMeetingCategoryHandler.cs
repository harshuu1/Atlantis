using MediatR;
using Interfaces;
using Application.Modules.MeetingCategory.Queries;
using Entities.Models.Response;

namespace Application.Modules.MeetingCategory.Handlers
{
    public class GetMeetingCategoryHandler(IMeetingCategory context) : IRequestHandler<GetMeetingCategoryQuery, Response>
    {
        private readonly IMeetingCategory _context = context;

        public async Task<Response> Handle(GetMeetingCategoryQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetMeetingCategory(request.Request);
            return result;
        }
    }
}
