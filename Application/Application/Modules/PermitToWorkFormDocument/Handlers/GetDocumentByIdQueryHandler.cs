using Interfaces;
using MediatR;
using static Application.Modules.PermitToWorkFormDocument.Queries.PermitToWorkFormDocumentQueries;
using DTOs.PermitToWorkFormDocument;

namespace Application.Modules.PermitToWorkFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IPermitToWorkFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, PermitToWorkFormDocumentDTO?>
    {
        private readonly IPermitToWorkFormDocument _repo = repo;

        public async Task<PermitToWorkFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
