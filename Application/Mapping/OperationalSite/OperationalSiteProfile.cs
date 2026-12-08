using Application.AuditResolver;
using AutoMapper;
using Entities.Models.OperationalSite;

namespace Mappings.OperationalSite
{
    public class OperationalSiteProfile : Profile
    {
        public OperationalSiteProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.OperationalSite.CardView.OperationalSiteCardViewProfileDTO, OperationalSiteModel>()
                .AfterMap<AuditResolver<DTOs.OperationalSite.CardView.OperationalSiteCardViewProfileDTO, OperationalSiteModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<OperationalSiteModel, DTOs.OperationalSite.List.OperationalSiteListProfileDTO>();

            #endregion
        }
    }
}
