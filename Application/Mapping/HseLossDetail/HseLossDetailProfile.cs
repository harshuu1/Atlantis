using Application.AuditResolver;
using AutoMapper;
using Entities.Models.HseLossDetail;

namespace Mappings.HseLossDetail
{
    public class HseLossDetailProfile : Profile
    {
        public HseLossDetailProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.HseLossDetail.CardView.HseLossDetailCardViewProfileDTO, HseLossDetailModel>()
                .AfterMap<AuditResolver<DTOs.HseLossDetail.CardView.HseLossDetailCardViewProfileDTO, HseLossDetailModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<HseLossDetailModel, DTOs.HseLossDetail.List.HseLossDetailListProfileDTO>();

            #endregion
        }
    }
}
