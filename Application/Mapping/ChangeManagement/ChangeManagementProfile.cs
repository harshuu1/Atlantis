using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ChangeManagement;

namespace Mappings.ChangeManagement
{
    public class ChangeManagementProfile : Profile
    {
        public ChangeManagementProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ChangeManagement.CardView.ChangeManagementCardViewProfileDTO, ChangeManagementModel>()
                .AfterMap<AuditResolver<DTOs.ChangeManagement.CardView.ChangeManagementCardViewProfileDTO, ChangeManagementModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ChangeManagementModel, DTOs.ChangeManagement.List.ChangeManagementListProfileDTO>();

            #endregion
        }
    }
}
