using Interfaces;
using MediatR;
using static Application.Modules.ActionItemFormDocument.Queries.ActionItemFormDocumentQueries;
using DTOs.ActionItemFormDocument;

namespace Application.Modules.ActionItemFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IActionItemFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, ActionItemFormDocumentDTO?>
    {
        private readonly IActionItemFormDocument _repo = repo;

        public async Task<ActionItemFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
