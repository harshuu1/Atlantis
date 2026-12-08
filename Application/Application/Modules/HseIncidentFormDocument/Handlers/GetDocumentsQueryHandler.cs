using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.HseIncidentFormDocument.Queries.HseIncidentFormDocumentQueries;

namespace Application.Modules.HseIncidentFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IHseIncidentFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IHseIncidentFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
