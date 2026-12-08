using Application.AuditResolver;
using AutoMapper;
using Entities.Models.MedicalClinicLog;

namespace Mappings.MedicalClinicLog
{
    public class MedicalClinicLogProfile : Profile
    {
        public MedicalClinicLogProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.MedicalClinicLog.CardView.MedicalClinicLogCardViewProfileDTO, MedicalClinicLogModel>()
                .AfterMap<AuditResolver<DTOs.MedicalClinicLog.CardView.MedicalClinicLogCardViewProfileDTO, MedicalClinicLogModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<MedicalClinicLogModel, DTOs.MedicalClinicLog.List.MedicalClinicLogListProfileDTO>();

            #endregion
        }
    }
}
