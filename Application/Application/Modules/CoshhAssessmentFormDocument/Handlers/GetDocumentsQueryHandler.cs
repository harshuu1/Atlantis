using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.CoshhAssessmentFormDocument.Queries.CoshhAssessmentFormDocumentQueries;

namespace Application.Modules.CoshhAssessmentFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(ICoshhAssessmentFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly ICoshhAssessmentFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
