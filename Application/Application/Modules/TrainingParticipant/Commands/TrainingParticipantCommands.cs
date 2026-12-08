using Entities.Models.TrainingParticipant;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.TrainingParticipant.CardView;

namespace Application.Modules.TrainingParticipant.Commands
{
     public sealed record CreateTrainingParticipantCommand(TrainingParticipantModel TrainingParticipant) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTrainingParticipantCommand(TrainingParticipantModel TrainingParticipant) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteTrainingParticipantCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateTrainingParticipantFormCommand(TrainingParticipantCardViewProfileDTO trainingparticipant) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateTrainingParticipantFormCommand(TrainingParticipantCardViewProfileDTO trainingparticipant) : IRequest<CreationResponseModel<Int32>>;
}
