using Interfaces;
using MediatR;
using static Application.Modules.HseIncidentFormDocument.Queries.HseIncidentFormDocumentQueries;
using DTOs.HseIncidentFormDocument;

namespace Application.Modules.HseIncidentFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IHseIncidentFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, HseIncidentFormDocumentDTO?>
    {
        private readonly IHseIncidentFormDocument _repo = repo;

        public async Task<HseIncidentFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
