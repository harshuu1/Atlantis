using DTOs.MeetingCategory;
using Entities.Models.MeetingCategory;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.MeetingCategory.Queries
{
     public sealed record GetAllMeetingCategorysQuery() : IRequest<IEnumerable<MeetingCategoryModel>>;
     public sealed record GetMeetingCategoryByIdQuery(Int32 Id) : IRequest<MeetingCategoryModel?>;
     public sealed record GetMeetingCategoryQuery(Request Request) : IRequest<Response>;
     public sealed record GetMeetingCategoryListProfileQuery(Request Request) : IRequest<Response>;
}
