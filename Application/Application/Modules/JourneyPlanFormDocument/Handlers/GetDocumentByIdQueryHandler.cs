using Interfaces;
using MediatR;
using static Application.Modules.JourneyPlanFormDocument.Queries.JourneyPlanFormDocumentQueries;
using DTOs.JourneyPlanFormDocument;

namespace Application.Modules.JourneyPlanFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IJourneyPlanFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, JourneyPlanFormDocumentDTO?>
    {
        private readonly IJourneyPlanFormDocument _repo = repo;

        public async Task<JourneyPlanFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
