using MediatR;
using Interfaces;
using Application.Modules.TrainingSession.Queries;
using Entities.Models.Response;

namespace Application.Modules.TrainingSession.Handlers
{
    public class GetTrainingSessionHandler(ITrainingSession context) : IRequestHandler<GetTrainingSessionQuery, Response>
    {
        private readonly ITrainingSession _context = context;

        public async Task<Response> Handle(GetTrainingSessionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetTrainingSession(request.Request);
            return result;
        }
    }
}
