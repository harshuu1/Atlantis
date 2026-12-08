using MediatR;
using Interfaces;
using Entities.Models.SafetyMeeting;
using Application.Modules.SafetyMeeting.Queries;

namespace Application.Modules.SafetyMeeting.Handlers
{
    public class GetAllSafetyMeetingsHandler(ISafetyMeeting context, IFieldPermission fieldPermission) : IRequestHandler<GetAllSafetyMeetingsQuery, IEnumerable<SafetyMeetingModel>>
    {
        private readonly ISafetyMeeting _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<SafetyMeetingModel>> Handle(GetAllSafetyMeetingsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllSafetyMeeting()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "SafetyMeeting");
            return items;
        }
    }
}
