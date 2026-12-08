using Entities.Models.MeetingMinuteItem;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.MeetingMinuteItem.CardView;

namespace Application.Modules.MeetingMinuteItem.Commands
{
     public sealed record CreateMeetingMinuteItemCommand(MeetingMinuteItemModel MeetingMinuteItem) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateMeetingMinuteItemCommand(MeetingMinuteItemModel MeetingMinuteItem) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteMeetingMinuteItemCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateMeetingMinuteItemFormCommand(MeetingMinuteItemCardViewProfileDTO meetingminuteitem) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateMeetingMinuteItemFormCommand(MeetingMinuteItemCardViewProfileDTO meetingminuteitem) : IRequest<CreationResponseModel<Int32>>;
}
