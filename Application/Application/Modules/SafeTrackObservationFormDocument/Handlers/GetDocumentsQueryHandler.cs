using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.SafeTrackObservationFormDocument.Queries.SafeTrackObservationFormDocumentQueries;

namespace Application.Modules.SafeTrackObservationFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(ISafeTrackObservationFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly ISafeTrackObservationFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
