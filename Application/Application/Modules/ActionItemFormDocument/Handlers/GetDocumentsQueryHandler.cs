using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.ActionItemFormDocument.Queries.ActionItemFormDocumentQueries;

namespace Application.Modules.ActionItemFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IActionItemFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IActionItemFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
