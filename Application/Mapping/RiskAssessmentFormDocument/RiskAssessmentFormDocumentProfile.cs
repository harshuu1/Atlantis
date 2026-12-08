using AutoMapper;
using Application.AuditResolver;
using DTOs.RiskAssessmentFormDocument;
using Entities.Models.RiskAssessment;

namespace Mappings.RiskAssessmentFormDocument
{
    public class RiskAssessmentFormDocumentProfile : Profile
    {
        public RiskAssessmentFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<RiskAssessmentFormDocumentDTO, RiskAssessmentFormDocumentModel>()
                .AfterMap<AuditResolver<RiskAssessmentFormDocumentDTO, RiskAssessmentFormDocumentModel>>();

             #endregion
        }
    }
}
