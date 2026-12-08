using Entities.Models.MeetingCategory;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.MeetingCategory.CardView;

namespace Application.Modules.MeetingCategory.Commands
{
     public sealed record CreateMeetingCategoryCommand(MeetingCategoryModel MeetingCategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateMeetingCategoryCommand(MeetingCategoryModel MeetingCategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteMeetingCategoryCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateMeetingCategoryFormCommand(MeetingCategoryCardViewProfileDTO meetingcategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateMeetingCategoryFormCommand(MeetingCategoryCardViewProfileDTO meetingcategory) : IRequest<CreationResponseModel<Int32>>;
}
