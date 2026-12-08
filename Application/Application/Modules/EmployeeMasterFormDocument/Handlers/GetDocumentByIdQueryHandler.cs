using Interfaces;
using MediatR;
using static Application.Modules.EmployeeMasterFormDocument.Queries.EmployeeMasterFormDocumentQueries;
using DTOs.EmployeeMasterFormDocument;

namespace Application.Modules.EmployeeMasterFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IEmployeeMasterFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, EmployeeMasterFormDocumentDTO?>
    {
        private readonly IEmployeeMasterFormDocument _repo = repo;

        public async Task<EmployeeMasterFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
