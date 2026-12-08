using DTOs.TrainingParticipant;
using Entities.Models.TrainingParticipant;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.TrainingParticipant.Queries
{
     public sealed record GetAllTrainingParticipantsQuery() : IRequest<IEnumerable<TrainingParticipantModel>>;
     public sealed record GetTrainingParticipantByIdQuery(Int32 Id) : IRequest<TrainingParticipantModel?>;
     public sealed record GetTrainingParticipantQuery(Request Request) : IRequest<Response>;
     public sealed record GetTrainingParticipantListProfileQuery(Request Request) : IRequest<Response>;
}
