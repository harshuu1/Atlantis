using Interfaces;
using MediatR;
using static Application.Modules.EquipmentRegistryFormDocument.Queries.EquipmentRegistryFormDocumentQueries;
using DTOs.EquipmentRegistryFormDocument;

namespace Application.Modules.EquipmentRegistryFormDocument.Handlers
{
    public class GetDocumentByIdQueryHandler(IEquipmentRegistryFormDocument repo) : IRequestHandler<GetDocumentByIdQuery, EquipmentRegistryFormDocumentDTO?>
    {
        private readonly IEquipmentRegistryFormDocument _repo = repo;

        public async Task<EquipmentRegistryFormDocumentDTO?> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetById(request.Id);
        }
    }
}
