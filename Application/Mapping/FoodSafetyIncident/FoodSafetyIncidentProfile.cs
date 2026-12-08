using Application.AuditResolver;
using AutoMapper;
using Entities.Models.FoodSafetyIncident;

namespace Mappings.FoodSafetyIncident
{
    public class FoodSafetyIncidentProfile : Profile
    {
        public FoodSafetyIncidentProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.FoodSafetyIncident.CardView.FoodSafetyIncidentCardViewProfileDTO, FoodSafetyIncidentModel>()
                .AfterMap<AuditResolver<DTOs.FoodSafetyIncident.CardView.FoodSafetyIncidentCardViewProfileDTO, FoodSafetyIncidentModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<FoodSafetyIncidentModel, DTOs.FoodSafetyIncident.List.FoodSafetyIncidentListProfileDTO>();

            #endregion
        }
    }
}
