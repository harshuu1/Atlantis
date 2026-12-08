using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.EmployeeCertificationFormDocument.Queries.EmployeeCertificationFormDocumentQueries;

namespace Application.Modules.EmployeeCertificationFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IEmployeeCertificationFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IEmployeeCertificationFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
