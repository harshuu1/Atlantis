using Interfaces;
using MediatR;
using static Application.Modules.EmployeeCertificationFormDocument.Queries.EmployeeCertificationFormDocumentQueries;
using DTOs.EmployeeCertificationFormDocument;

namespace Application.Modules.EmployeeCertificationFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IEmployeeCertificationFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, EmployeeCertificationFormDocumentDTO?>
    {
        private readonly IEmployeeCertificationFormDocument _repo = repo;

        public async Task<EmployeeCertificationFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
