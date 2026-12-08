using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.ComplianceExecutionFormDocument.Queries.ComplianceExecutionFormDocumentQueries;

namespace Application.Modules.ComplianceExecutionFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IComplianceExecutionFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IComplianceExecutionFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
