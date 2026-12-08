using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.SafetyMeetingFormDocument.Queries.SafetyMeetingFormDocumentQueries;

namespace Application.Modules.SafetyMeetingFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(ISafetyMeetingFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly ISafetyMeetingFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
