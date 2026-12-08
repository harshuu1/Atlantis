using Application.AuditResolver;
using AutoMapper;
using Entities.Models.JourneyPlan;

namespace Mappings.JourneyPlan
{
    public class JourneyPlanProfile : Profile
    {
        public JourneyPlanProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.JourneyPlan.CardView.JourneyPlanCardViewProfileDTO, JourneyPlanModel>()
                .AfterMap<AuditResolver<DTOs.JourneyPlan.CardView.JourneyPlanCardViewProfileDTO, JourneyPlanModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<JourneyPlanModel, DTOs.JourneyPlan.List.JourneyPlanListProfileDTO>();

            #endregion
        }
    }
}
