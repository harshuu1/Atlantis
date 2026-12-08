using Interfaces;
using MediatR;
using static Application.Modules.FitToWorkRecordFormDocument.Queries.FitToWorkRecordFormDocumentQueries;
using DTOs.FitToWorkRecordFormDocument;

namespace Application.Modules.FitToWorkRecordFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IFitToWorkRecordFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, FitToWorkRecordFormDocumentDTO?>
    {
        private readonly IFitToWorkRecordFormDocument _repo = repo;

        public async Task<FitToWorkRecordFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
