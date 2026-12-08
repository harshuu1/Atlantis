using MediatR;
using Interfaces;
using Application.Modules.TrainingParticipant.Queries;
using Entities.Models.Response;

namespace Application.Modules.TrainingParticipant.Handlers
{
    public class GetTrainingParticipantHandler(ITrainingParticipant context) : IRequestHandler<GetTrainingParticipantQuery, Response>
    {
        private readonly ITrainingParticipant _context = context;

        public async Task<Response> Handle(GetTrainingParticipantQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTrainingParticipant(request.Request);
            return result;
        }
    }
}
