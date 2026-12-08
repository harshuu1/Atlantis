using Interfaces;
using MediatR;
using static Application.Modules.HseInvestigationFormDocument.Queries.HseInvestigationFormDocumentQueries;
using DTOs.HseInvestigationFormDocument;

namespace Application.Modules.HseInvestigationFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IHseInvestigationFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, HseInvestigationFormDocumentDTO?>
    {
        private readonly IHseInvestigationFormDocument _repo = repo;

        public async Task<HseInvestigationFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
