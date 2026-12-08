using DTOs.SafetyMeeting;
using Entities.Models.SafetyMeeting;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.SafetyMeeting.Queries
{
     public sealed record GetAllSafetyMeetingsQuery() : IRequest<IEnumerable<SafetyMeetingModel>>;
     public sealed record GetSafetyMeetingByIdQuery(Int32 Id) : IRequest<SafetyMeetingModel?>;
     public sealed record GetSafetyMeetingQuery(Request Request) : IRequest<Response>;
     public sealed record GetSafetyMeetingListProfileQuery(Request Request) : IRequest<Response>;
}
