using MediatR;
using Interfaces;
using DTOs.EquipmentRegistry;
using Application.Modules.EquipmentRegistry.Queries;
using Entities.Models.EquipmentRegistry;

namespace Application.Modules.EquipmentRegistry.Handlers
{
    public class GetEquipmentRegistryByIdHandler(IEquipmentRegistry context, IFieldPermission fieldPermission) : IRequestHandler<GetEquipmentRegistryByIdQuery, EquipmentRegistryModel?>
    {
        private readonly IEquipmentRegistry _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<EquipmentRegistryModel?> Handle(GetEquipmentRegistryByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetEquipmentRegistryById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "EquipmentRegistry");
            return item;
        }
    }
}
