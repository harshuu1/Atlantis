using AutoMapper;
using Application.AuditResolver;
using DTOs.CoshhAssessmentFormDocument;
using Entities.Models.CoshhAssessment;

namespace Mappings.CoshhAssessmentFormDocument
{
    public class CoshhAssessmentFormDocumentProfile : Profile
    {
        public CoshhAssessmentFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<CoshhAssessmentFormDocumentDTO, CoshhAssessmentFormDocumentModel>()
                .AfterMap<AuditResolver<CoshhAssessmentFormDocumentDTO, CoshhAssessmentFormDocumentModel>>();

             #endregion
        }
    }
}
