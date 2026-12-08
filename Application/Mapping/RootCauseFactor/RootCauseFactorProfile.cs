using Application.AuditResolver;
using AutoMapper;
using Entities.Models.RootCauseFactor;

namespace Mappings.RootCauseFactor
{
    public class RootCauseFactorProfile : Profile
    {
        public RootCauseFactorProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.RootCauseFactor.CardView.RootCauseFactorCardViewProfileDTO, RootCauseFactorModel>()
                .AfterMap<AuditResolver<DTOs.RootCauseFactor.CardView.RootCauseFactorCardViewProfileDTO, RootCauseFactorModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<RootCauseFactorModel, DTOs.RootCauseFactor.List.RootCauseFactorListProfileDTO>();

            #endregion
        }
    }
}
