using Application.AuditResolver;
using AutoMapper;
using Entities.Models.HseInvestigation;

namespace Mappings.HseInvestigation
{
    public class HseInvestigationProfile : Profile
    {
        public HseInvestigationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.HseInvestigation.CardView.HseInvestigationCardViewProfileDTO, HseInvestigationModel>()
                .AfterMap<AuditResolver<DTOs.HseInvestigation.CardView.HseInvestigationCardViewProfileDTO, HseInvestigationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<HseInvestigationModel, DTOs.HseInvestigation.List.HseInvestigationListProfileDTO>();

            #endregion
        }
    }
}
