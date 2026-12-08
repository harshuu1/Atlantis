using DTOs.TrainingSession;
using Entities.Models.TrainingSession;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.TrainingSession.Queries
{
     public sealed record GetAllTrainingSessionsQuery() : IRequest<IEnumerable<TrainingSessionModel>>;
     public sealed record GetTrainingSessionByIdQuery(Int32 Id) : IRequest<TrainingSessionModel?>;
     public sealed record GetTrainingSessionQuery(Request Request) : IRequest<Response>;
     public sealed record GetTrainingSessionListProfileQuery(Request Request) : IRequest<Response>;
}
