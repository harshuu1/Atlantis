using MediatR;
using Interfaces;
using DTOs.SafetyMeeting;
using Application.Modules.SafetyMeeting.Queries;
using Entities.Models.SafetyMeeting;

namespace Application.Modules.SafetyMeeting.Handlers
{
    public class GetSafetyMeetingByIdHandler(ISafetyMeeting context, IFieldPermission fieldPermission) : IRequestHandler<GetSafetyMeetingByIdQuery, SafetyMeetingModel?>
    {
        private readonly ISafetyMeeting _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<SafetyMeetingModel?> Handle(GetSafetyMeetingByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetSafetyMeetingById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "SafetyMeeting");
            return item;
        }
    }
}
