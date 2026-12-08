using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.ServiceQualityEventFormDocument.Queries.ServiceQualityEventFormDocumentQueries;

namespace Application.Modules.ServiceQualityEventFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IServiceQualityEventFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IServiceQualityEventFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
