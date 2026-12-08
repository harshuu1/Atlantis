using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.JourneyPlanFormDocument.Queries.JourneyPlanFormDocumentQueries;

namespace Application.Modules.JourneyPlanFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IJourneyPlanFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IJourneyPlanFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
