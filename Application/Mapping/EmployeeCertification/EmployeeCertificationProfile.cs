using Application.AuditResolver;
using AutoMapper;
using Entities.Models.EmployeeCertification;

namespace Mappings.EmployeeCertification
{
    public class EmployeeCertificationProfile : Profile
    {
        public EmployeeCertificationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.EmployeeCertification.CardView.EmployeeCertificationCardViewProfileDTO, EmployeeCertificationModel>()
                .AfterMap<AuditResolver<DTOs.EmployeeCertification.CardView.EmployeeCertificationCardViewProfileDTO, EmployeeCertificationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<EmployeeCertificationModel, DTOs.EmployeeCertification.List.EmployeeCertificationListProfileDTO>();

            #endregion
        }
    }
}
