using Entities.Models.EquipmentCategory;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.EquipmentCategory.CardView;

namespace Application.Modules.EquipmentCategory.Commands
{
     public sealed record CreateEquipmentCategoryCommand(EquipmentCategoryModel EquipmentCategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateEquipmentCategoryCommand(EquipmentCategoryModel EquipmentCategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteEquipmentCategoryCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateEquipmentCategoryFormCommand(EquipmentCategoryCardViewProfileDTO equipmentcategory) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateEquipmentCategoryFormCommand(EquipmentCategoryCardViewProfileDTO equipmentcategory) : IRequest<CreationResponseModel<Int32>>;
}
