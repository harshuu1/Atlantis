using Application.AuditResolver;
using AutoMapper;
using Entities.Models.NonConformance;

namespace Mappings.NonConformance
{
    public class NonConformanceProfile : Profile
    {
        public NonConformanceProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.NonConformance.CardView.NonConformanceCardViewProfileDTO, NonConformanceModel>()
                .AfterMap<AuditResolver<DTOs.NonConformance.CardView.NonConformanceCardViewProfileDTO, NonConformanceModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<NonConformanceModel, DTOs.NonConformance.List.NonConformanceListProfileDTO>();

            #endregion
        }
    }
}
