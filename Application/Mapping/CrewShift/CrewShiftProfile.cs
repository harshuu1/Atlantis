using Application.AuditResolver;
using AutoMapper;
using Entities.Models.CrewShift;

namespace Mappings.CrewShift
{
    public class CrewShiftProfile : Profile
    {
        public CrewShiftProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.CrewShift.CardView.CrewShiftCardViewProfileDTO, CrewShiftModel>()
                .AfterMap<AuditResolver<DTOs.CrewShift.CardView.CrewShiftCardViewProfileDTO, CrewShiftModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<CrewShiftModel, DTOs.CrewShift.List.CrewShiftListProfileDTO>();

            #endregion
        }
    }
}
