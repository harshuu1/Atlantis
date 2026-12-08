using Interfaces;
using MediatR;
using static Application.Modules.ChangeManagementFormDocument.Queries.ChangeManagementFormDocumentQueries;
using DTOs.ChangeManagementFormDocument;

namespace Application.Modules.ChangeManagementFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IChangeManagementFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, ChangeManagementFormDocumentDTO?>
    {
        private readonly IChangeManagementFormDocument _repo = repo;

        public async Task<ChangeManagementFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
