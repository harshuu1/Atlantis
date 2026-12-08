using Application.AuditResolver;
using AutoMapper;
using Entities.Models.EquipmentCategory;

namespace Mappings.EquipmentCategory
{
    public class EquipmentCategoryProfile : Profile
    {
        public EquipmentCategoryProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.EquipmentCategory.CardView.EquipmentCategoryCardViewProfileDTO, EquipmentCategoryModel>()
                .AfterMap<AuditResolver<DTOs.EquipmentCategory.CardView.EquipmentCategoryCardViewProfileDTO, EquipmentCategoryModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<EquipmentCategoryModel, DTOs.EquipmentCategory.List.EquipmentCategoryListProfileDTO>();

            #endregion
        }
    }
}
