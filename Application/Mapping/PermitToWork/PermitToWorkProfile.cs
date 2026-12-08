using Application.AuditResolver;
using AutoMapper;
using Entities.Models.PermitToWork;

namespace Mappings.PermitToWork
{
    public class PermitToWorkProfile : Profile
    {
        public PermitToWorkProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.PermitToWork.CardView.PermitToWorkCardViewProfileDTO, PermitToWorkModel>()
                .AfterMap<AuditResolver<DTOs.PermitToWork.CardView.PermitToWorkCardViewProfileDTO, PermitToWorkModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<PermitToWorkModel, DTOs.PermitToWork.List.PermitToWorkListProfileDTO>();

            #endregion
        }
    }
}
