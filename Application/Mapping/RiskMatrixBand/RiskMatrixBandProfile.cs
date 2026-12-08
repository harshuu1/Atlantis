using Application.AuditResolver;
using AutoMapper;
using Entities.Models.RiskMatrixBand;

namespace Mappings.RiskMatrixBand
{
    public class RiskMatrixBandProfile : Profile
    {
        public RiskMatrixBandProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.RiskMatrixBand.CardView.RiskMatrixBandCardViewProfileDTO, RiskMatrixBandModel>()
                .AfterMap<AuditResolver<DTOs.RiskMatrixBand.CardView.RiskMatrixBandCardViewProfileDTO, RiskMatrixBandModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<RiskMatrixBandModel, DTOs.RiskMatrixBand.List.RiskMatrixBandListProfileDTO>();

            #endregion
        }
    }
}
