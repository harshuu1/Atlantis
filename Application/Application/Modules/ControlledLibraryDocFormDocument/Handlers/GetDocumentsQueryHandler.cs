using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.ControlledLibraryDocFormDocument.Queries.ControlledLibraryDocFormDocumentQueries;

namespace Application.Modules.ControlledLibraryDocFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IControlledLibraryDocFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IControlledLibraryDocFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
