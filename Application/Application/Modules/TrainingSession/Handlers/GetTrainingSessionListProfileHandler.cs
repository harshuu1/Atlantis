using MediatR;
using Interfaces;
using Application.Modules.TrainingSession.Queries;
using Entities.Models.Response;

namespace Application.Modules.TrainingSession.Handlers
{
    public class GetTrainingSessionListProfileHandler(ITrainingSession context) : IRequestHandler<GetTrainingSessionListProfileQuery, Response>
    {
        private readonly ITrainingSession _context = context;

        public async Task<Response> Handle(GetTrainingSessionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTrainingSession_TrainingSessionListProfile(request.Request);
            return result;
        }
    }
}
