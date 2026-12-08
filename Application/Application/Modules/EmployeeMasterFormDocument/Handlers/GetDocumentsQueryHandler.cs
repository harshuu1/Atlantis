using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.EmployeeMasterFormDocument.Queries.EmployeeMasterFormDocumentQueries;

namespace Application.Modules.EmployeeMasterFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IEmployeeMasterFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IEmployeeMasterFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
