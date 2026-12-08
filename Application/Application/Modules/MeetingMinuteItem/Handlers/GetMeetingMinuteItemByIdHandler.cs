using MediatR;
using Interfaces;
using DTOs.MeetingMinuteItem;
using Application.Modules.MeetingMinuteItem.Queries;
using Entities.Models.MeetingMinuteItem;

namespace Application.Modules.MeetingMinuteItem.Handlers
{
    public class GetMeetingMinuteItemByIdHandler(IMeetingMinuteItem context, IFieldPermission fieldPermission) : IRequestHandler<GetMeetingMinuteItemByIdQuery, MeetingMinuteItemModel?>
    {
        private readonly IMeetingMinuteItem _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<MeetingMinuteItemModel?> Handle(GetMeetingMinuteItemByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetMeetingMinuteItemById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "MeetingMinuteItem");
            return item;
        }
    }
}
