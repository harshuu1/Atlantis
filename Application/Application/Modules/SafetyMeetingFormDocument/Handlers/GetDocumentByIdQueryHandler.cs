using Interfaces;
using MediatR;
using static Application.Modules.SafetyMeetingFormDocument.Queries.SafetyMeetingFormDocumentQueries;
using DTOs.SafetyMeetingFormDocument;

namespace Application.Modules.SafetyMeetingFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(ISafetyMeetingFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, SafetyMeetingFormDocumentDTO?>
    {
        private readonly ISafetyMeetingFormDocument _repo = repo;

        public async Task<SafetyMeetingFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
