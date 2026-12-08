using MediatR;
using Interfaces;
using Entities.Models.EquipmentRegistry;
using Application.Modules.EquipmentRegistry.Queries;

namespace Application.Modules.EquipmentRegistry.Handlers
{
    public class GetAllEquipmentRegistrysHandler(IEquipmentRegistry context, IFieldPermission fieldPermission) : IRequestHandler<GetAllEquipmentRegistrysQuery, IEnumerable<EquipmentRegistryModel>>
    {
        private readonly IEquipmentRegistry _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<EquipmentRegistryModel>> Handle(GetAllEquipmentRegistrysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllEquipmentRegistry()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "EquipmentRegistry");
            return items;
        }
    }
}
