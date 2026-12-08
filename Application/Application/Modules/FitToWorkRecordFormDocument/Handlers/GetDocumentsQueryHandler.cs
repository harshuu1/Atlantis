using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.FitToWorkRecordFormDocument.Queries.FitToWorkRecordFormDocumentQueries;

namespace Application.Modules.FitToWorkRecordFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IFitToWorkRecordFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IFitToWorkRecordFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
