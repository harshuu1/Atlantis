using Interfaces;
using MediatR;
using static Application.Modules.HseSafetyAlertFormDocument.Queries.HseSafetyAlertFormDocumentQueries;
using DTOs.HseSafetyAlertFormDocument;

namespace Application.Modules.HseSafetyAlertFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IHseSafetyAlertFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, HseSafetyAlertFormDocumentDTO?>
    {
        private readonly IHseSafetyAlertFormDocument _repo = repo;

        public async Task<HseSafetyAlertFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
