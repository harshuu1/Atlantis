using Interfaces;
using MediatR;
using Entities.Models.Response;
using static Application.Modules.EquipmentRegistryFormDocument.Queries.EquipmentRegistryFormDocumentQueries;

namespace Application.Modules.EquipmentRegistryFormDocument.Handlers
{
    public class GetDocumentsQueryHandler(IEquipmentRegistryFormDocument repo) : IRequestHandler<GetDocumentsQuery, Response>
    {
        private readonly IEquipmentRegistryFormDocument _repo = repo;

        public async Task<Response> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetAll(request.Request, request.id);
        }
    }
}
