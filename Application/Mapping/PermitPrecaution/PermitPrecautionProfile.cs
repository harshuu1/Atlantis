using Application.AuditResolver;
using AutoMapper;
using Entities.Models.PermitPrecaution;

namespace Mappings.PermitPrecaution
{
    public class PermitPrecautionProfile : Profile
    {
        public PermitPrecautionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.PermitPrecaution.CardView.PermitPrecautionCardViewProfileDTO, PermitPrecautionModel>()
                .AfterMap<AuditResolver<DTOs.PermitPrecaution.CardView.PermitPrecautionCardViewProfileDTO, PermitPrecautionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<PermitPrecautionModel, DTOs.PermitPrecaution.List.PermitPrecautionListProfileDTO>();

            #endregion
        }
    }
}
