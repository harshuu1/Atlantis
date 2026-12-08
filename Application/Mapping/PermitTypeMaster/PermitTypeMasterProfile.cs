using Application.AuditResolver;
using AutoMapper;
using Entities.Models.PermitTypeMaster;

namespace Mappings.PermitTypeMaster
{
    public class PermitTypeMasterProfile : Profile
    {
        public PermitTypeMasterProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.PermitTypeMaster.CardView.PermitTypeMasterCardViewProfileDTO, PermitTypeMasterModel>()
                .AfterMap<AuditResolver<DTOs.PermitTypeMaster.CardView.PermitTypeMasterCardViewProfileDTO, PermitTypeMasterModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<PermitTypeMasterModel, DTOs.PermitTypeMaster.List.PermitTypeMasterListProfileDTO>();

            #endregion
        }
    }
}
