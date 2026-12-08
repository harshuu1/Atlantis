using MediatR;
using Interfaces;
using Application.Modules.TrainingParticipant.Queries;
using Entities.Models.Response;

namespace Application.Modules.TrainingParticipant.Handlers
{
    public class GetTrainingParticipantListProfileHandler(ITrainingParticipant context) : IRequestHandler<GetTrainingParticipantListProfileQuery, Response>
    {
        private readonly ITrainingParticipant _context = context;

        public async Task<Response> Handle(GetTrainingParticipantListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTrainingParticipant_TrainingParticipantListProfile(request.Request);
            return result;
        }
    }
}
