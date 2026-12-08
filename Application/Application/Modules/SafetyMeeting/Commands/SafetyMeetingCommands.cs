using Entities.Models.SafetyMeeting;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.SafetyMeeting.CardView;

namespace Application.Modules.SafetyMeeting.Commands
{
     public sealed record CreateSafetyMeetingCommand(SafetyMeetingModel SafetyMeeting) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateSafetyMeetingCommand(SafetyMeetingModel SafetyMeeting) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteSafetyMeetingCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateSafetyMeetingFormCommand(SafetyMeetingCardViewProfileDTO safetymeeting) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateSafetyMeetingFormCommand(SafetyMeetingCardViewProfileDTO safetymeeting) : IRequest<CreationResponseModel<Int32>>;
}
