using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.ChangeManagementFormDocument.Queries.ChangeManagementFormDocumentQueries;

namespace Application.Modules.ChangeManagementFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IChangeManagementFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IChangeManagementFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
