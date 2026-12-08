using Application.AuditResolver;
using AutoMapper;
using Entities.Models.HseSafetyAlert;

namespace Mappings.HseSafetyAlert
{
    public class HseSafetyAlertProfile : Profile
    {
        public HseSafetyAlertProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.HseSafetyAlert.CardView.HseSafetyAlertCardViewProfileDTO, HseSafetyAlertModel>()
                .AfterMap<AuditResolver<DTOs.HseSafetyAlert.CardView.HseSafetyAlertCardViewProfileDTO, HseSafetyAlertModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<HseSafetyAlertModel, DTOs.HseSafetyAlert.List.HseSafetyAlertListProfileDTO>();

            #endregion
        }
    }
}
