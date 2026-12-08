using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.NonConformanceFormDocument.Queries.NonConformanceFormDocumentQueries;

namespace Application.Modules.NonConformanceFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(INonConformanceFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly INonConformanceFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
