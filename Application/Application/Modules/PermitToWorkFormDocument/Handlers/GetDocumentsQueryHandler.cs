using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.PermitToWorkFormDocument.Queries.PermitToWorkFormDocumentQueries;

namespace Application.Modules.PermitToWorkFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IPermitToWorkFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IPermitToWorkFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
