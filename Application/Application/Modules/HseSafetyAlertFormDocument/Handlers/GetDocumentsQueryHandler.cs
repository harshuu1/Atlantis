using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.HseSafetyAlertFormDocument.Queries.HseSafetyAlertFormDocumentQueries;

namespace Application.Modules.HseSafetyAlertFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IHseSafetyAlertFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IHseSafetyAlertFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
