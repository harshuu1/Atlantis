using Application.AuditResolver;
using AutoMapper;
using Entities.Models.HseIncident;

namespace Mappings.HseIncident
{
    public class HseIncidentProfile : Profile
    {
        public HseIncidentProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.HseIncident.CardView.HseIncidentCardViewProfileDTO, HseIncidentModel>()
                .AfterMap<AuditResolver<DTOs.HseIncident.CardView.HseIncidentCardViewProfileDTO, HseIncidentModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<HseIncidentModel, DTOs.HseIncident.List.HseIncidentListProfileDTO>();

            #endregion
        }
    }
}
