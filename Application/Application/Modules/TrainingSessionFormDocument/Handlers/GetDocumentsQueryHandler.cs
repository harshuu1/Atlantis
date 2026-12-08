using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.TrainingSessionFormDocument.Queries.TrainingSessionFormDocumentQueries;

namespace Application.Modules.TrainingSessionFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(ITrainingSessionFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly ITrainingSessionFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
