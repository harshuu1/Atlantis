using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.RiskAssessmentFormDocument.Queries.RiskAssessmentFormDocumentQueries;

namespace Application.Modules.RiskAssessmentFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IRiskAssessmentFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IRiskAssessmentFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
