using AutoMapper;
using Application.AuditResolver;
using DTOs.MedicalClinicLogFormDocument;
using Entities.Models.MedicalClinicLog;

namespace Mappings.MedicalClinicLogFormDocument
{
    public class MedicalClinicLogFormDocumentProfile : Profile
    {
        public MedicalClinicLogFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<MedicalClinicLogFormDocumentDTO, MedicalClinicLogFormDocumentModel>()
                .AfterMap<AuditResolver<MedicalClinicLogFormDocumentDTO, MedicalClinicLogFormDocumentModel>>();

             #endregion
        }
    }
}
