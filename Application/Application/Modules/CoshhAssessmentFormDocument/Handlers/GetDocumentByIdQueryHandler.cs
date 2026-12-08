using Interfaces;
using MediatR;
using static Application.Modules.CoshhAssessmentFormDocument.Queries.CoshhAssessmentFormDocumentQueries;
using DTOs.CoshhAssessmentFormDocument;

namespace Application.Modules.CoshhAssessmentFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(ICoshhAssessmentFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, CoshhAssessmentFormDocumentDTO?>
    {
        private readonly ICoshhAssessmentFormDocument _repo = repo;

        public async Task<CoshhAssessmentFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
