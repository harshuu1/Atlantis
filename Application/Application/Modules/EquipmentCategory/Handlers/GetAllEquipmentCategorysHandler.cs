using MediatR;
using Interfaces;
using Entities.Models.EquipmentCategory;
using Application.Modules.EquipmentCategory.Queries;

namespace Application.Modules.EquipmentCategory.Handlers
{
    public class GetAllEquipmentCategorysHandler(IEquipmentCategory context, IFieldPermission fieldPermission) : IRequestHandler<GetAllEquipmentCategorysQuery, IEnumerable<EquipmentCategoryModel>>
    {
        private readonly IEquipmentCategory _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<EquipmentCategoryModel>> Handle(GetAllEquipmentCategorysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllEquipmentCategory()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "EquipmentCategory");
            return items;
        }
    }
}
