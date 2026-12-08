using Application.AuditResolver;
using AutoMapper;
using Entities.Models.EquipmentRegistry;

namespace Mappings.EquipmentRegistry
{
    public class EquipmentRegistryProfile : Profile
    {
        public EquipmentRegistryProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.EquipmentRegistry.CardView.EquipmentRegistryCardViewProfileDTO, EquipmentRegistryModel>()
                .AfterMap<AuditResolver<DTOs.EquipmentRegistry.CardView.EquipmentRegistryCardViewProfileDTO, EquipmentRegistryModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<EquipmentRegistryModel, DTOs.EquipmentRegistry.List.EquipmentRegistryListProfileDTO>();

            #endregion
        }
    }
}
