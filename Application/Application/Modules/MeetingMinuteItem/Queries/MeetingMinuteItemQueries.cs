using DTOs.MeetingMinuteItem;
using Entities.Models.MeetingMinuteItem;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.MeetingMinuteItem.Queries
{
     public sealed record GetAllMeetingMinuteItemsQuery() : IRequest<IEnumerable<MeetingMinuteItemModel>>;
     public sealed record GetMeetingMinuteItemByIdQuery(Int32 Id) : IRequest<MeetingMinuteItemModel?>;
     public sealed record GetMeetingMinuteItemQuery(Request Request) : IRequest<Response>;
     public sealed record GetMeetingMinuteItemListProfileQuery(Request Request) : IRequest<Response>;
}
