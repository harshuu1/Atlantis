using Interfaces;
using MediatR;
using static Application.Modules.NonConformanceFormDocument.Queries.NonConformanceFormDocumentQueries;
using DTOs.NonConformanceFormDocument;

namespace Application.Modules.NonConformanceFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(INonConformanceFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, NonConformanceFormDocumentDTO?>
    {
        private readonly INonConformanceFormDocument _repo = repo;

        public async Task<NonConformanceFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
