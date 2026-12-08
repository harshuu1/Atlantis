using MediatR;
using Interfaces;
using DTOs.EquipmentCategory;
using Application.Modules.EquipmentCategory.Queries;
using Entities.Models.EquipmentCategory;

namespace Application.Modules.EquipmentCategory.Handlers
{
    public class GetEquipmentCategoryByIdHandler(IEquipmentCategory context, IFieldPermission fieldPermission) : IRequestHandler<GetEquipmentCategoryByIdQuery, EquipmentCategoryModel?>
    {
        private readonly IEquipmentCategory _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<EquipmentCategoryModel?> Handle(GetEquipmentCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetEquipmentCategoryById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "EquipmentCategory");
            return item;
        }
    }
}
