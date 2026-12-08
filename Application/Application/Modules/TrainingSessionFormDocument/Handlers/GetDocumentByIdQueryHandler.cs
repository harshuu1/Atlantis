using Interfaces;
using MediatR;
using static Application.Modules.TrainingSessionFormDocument.Queries.TrainingSessionFormDocumentQueries;
using DTOs.TrainingSessionFormDocument;

namespace Application.Modules.TrainingSessionFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(ITrainingSessionFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, TrainingSessionFormDocumentDTO?>
    {
        private readonly ITrainingSessionFormDocument _repo = repo;

        public async Task<TrainingSessionFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
