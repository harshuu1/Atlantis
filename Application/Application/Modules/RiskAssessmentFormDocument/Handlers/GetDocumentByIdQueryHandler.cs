using Interfaces;
using MediatR;
using static Application.Modules.RiskAssessmentFormDocument.Queries.RiskAssessmentFormDocumentQueries;
using DTOs.RiskAssessmentFormDocument;

namespace Application.Modules.RiskAssessmentFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IRiskAssessmentFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, RiskAssessmentFormDocumentDTO?>
    {
        private readonly IRiskAssessmentFormDocument _repo = repo;

        public async Task<RiskAssessmentFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
