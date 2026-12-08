using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.HseInvestigationFormDocument.Queries.HseInvestigationFormDocumentQueries;

namespace Application.Modules.HseInvestigationFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IHseInvestigationFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IHseInvestigationFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
