using Interfaces;
using MediatR;
using static Application.Modules.ControlledLibraryDocFormDocument.Queries.ControlledLibraryDocFormDocumentQueries;
using DTOs.ControlledLibraryDocFormDocument;

namespace Application.Modules.ControlledLibraryDocFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IControlledLibraryDocFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, ControlledLibraryDocFormDocumentDTO?>
    {
        private readonly IControlledLibraryDocFormDocument _repo = repo;

        public async Task<ControlledLibraryDocFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
