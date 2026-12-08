using Entities.Models.SafeTrackObservation;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.SafeTrackObservation.CardView;

namespace Application.Modules.SafeTrackObservation.Commands
{
     public sealed record CreateSafeTrackObservationCommand(SafeTrackObservationModel SafeTrackObservation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateSafeTrackObservationCommand(SafeTrackObservationModel SafeTrackObservation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteSafeTrackObservationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateSafeTrackObservationFormCommand(SafeTrackObservationCardViewProfileDTO safetrackobservation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateSafeTrackObservationFormCommand(SafeTrackObservationCardViewProfileDTO safetrackobservation) : IRequest<CreationResponseModel<Int32>>;
}
