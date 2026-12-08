using Interfaces;
using MediatR;
using static Application.Modules.SafeTrackObservationFormDocument.Queries.SafeTrackObservationFormDocumentQueries;
using DTOs.SafeTrackObservationFormDocument;

namespace Application.Modules.SafeTrackObservationFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(ISafeTrackObservationFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, SafeTrackObservationFormDocumentDTO?>
    {
        private readonly ISafeTrackObservationFormDocument _repo = repo;

        public async Task<SafeTrackObservationFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
