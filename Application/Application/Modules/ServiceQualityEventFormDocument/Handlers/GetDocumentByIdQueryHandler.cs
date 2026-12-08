using Interfaces;
using MediatR;
using static Application.Modules.ServiceQualityEventFormDocument.Queries.ServiceQualityEventFormDocumentQueries;
using DTOs.ServiceQualityEventFormDocument;

namespace Application.Modules.ServiceQualityEventFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IServiceQualityEventFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, ServiceQualityEventFormDocumentDTO?>
    {
        private readonly IServiceQualityEventFormDocument _repo = repo;

        public async Task<ServiceQualityEventFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
