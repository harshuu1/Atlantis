using Entities.Models.TrainingSession;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.TrainingSession.CardView;

namespace Application.Modules.TrainingSession.Commands
{
     public sealed record CreateTrainingSessionCommand(TrainingSessionModel TrainingSession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTrainingSessionCommand(TrainingSessionModel TrainingSession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteTrainingSessionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateTrainingSessionFormCommand(TrainingSessionCardViewProfileDTO trainingsession) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTrainingSessionFormCommand(TrainingSessionCardViewProfileDTO trainingsession) : IRequest<CreationResponseModel<Int32>>;
}
