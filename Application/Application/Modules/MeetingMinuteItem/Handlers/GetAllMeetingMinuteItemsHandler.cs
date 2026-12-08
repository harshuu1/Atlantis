using MediatR;
using Interfaces;
using Entities.Models.MeetingMinuteItem;
using Application.Modules.MeetingMinuteItem.Queries;

namespace Application.Modules.MeetingMinuteItem.Handlers
{
    public class GetAllMeetingMinuteItemsHandler(IMeetingMinuteItem context, IFieldPermission fieldPermission) : IRequestHandler<GetAllMeetingMinuteItemsQuery, IEnumerable<MeetingMinuteItemModel>>
    {
        private readonly IMeetingMinuteItem _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<MeetingMinuteItemModel>> Handle(GetAllMeetingMinuteItemsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllMeetingMinuteItem()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "MeetingMinuteItem");
            return items;
        }
    }
}
