using Application.AuditResolver;
using AutoMapper;
using Entities.Models.JourneyVehicle;

namespace Mappings.JourneyVehicle
{
    public class JourneyVehicleProfile : Profile
    {
        public JourneyVehicleProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.JourneyVehicle.CardView.JourneyVehicleCardViewProfileDTO, JourneyVehicleModel>()
                .AfterMap<AuditResolver<DTOs.JourneyVehicle.CardView.JourneyVehicleCardViewProfileDTO, JourneyVehicleModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<JourneyVehicleModel, DTOs.JourneyVehicle.List.JourneyVehicleListProfileDTO>();

            #endregion
        }
    }
}
