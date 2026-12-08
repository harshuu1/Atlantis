using AutoMapper;
using Application.AuditResolver;
using DTOs.EquipmentRegistryFormDocument;
using Entities.Models.EquipmentRegistry;

namespace Mappings.EquipmentRegistryFormDocument
{
    public class EquipmentRegistryFormDocumentProfile : Profile
    {
        public EquipmentRegistryFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<EquipmentRegistryFormDocumentDTO, EquipmentRegistryFormDocumentModel>()
                .AfterMap<AuditResolver<EquipmentRegistryFormDocumentDTO, EquipmentRegistryFormDocumentModel>>();

             #endregion
        }
    }
}
