using Interfaces;
using MediatR;
using static Application.Modules.ComplianceExecutionFormDocument.Queries.ComplianceExecutionFormDocumentQueries;
using DTOs.ComplianceExecutionFormDocument;

namespace Application.Modules.ComplianceExecutionFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IComplianceExecutionFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, ComplianceExecutionFormDocumentDTO?>
    {
        private readonly IComplianceExecutionFormDocument _repo = repo;

        public async Task<ComplianceExecutionFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
