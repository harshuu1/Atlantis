using AutoMapper;
using Application.AuditResolver;
using DTOs.FoodSafetyIncidentFormDocument;
using Entities.Models.FoodSafetyIncident;

namespace Mappings.FoodSafetyIncidentFormDocument
{
    public class FoodSafetyIncidentFormDocumentProfile : Profile
    {
        public FoodSafetyIncidentFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<FoodSafetyIncidentFormDocumentDTO, FoodSafetyIncidentFormDocumentModel>()
                .AfterMap<AuditResolver<FoodSafetyIncidentFormDocumentDTO, FoodSafetyIncidentFormDocumentModel>>();

             #endregion
        }
    }
}
