using Application.AuditResolver;
using AutoMapper;
using Entities.Models.CoshhAssessment;

namespace Mappings.CoshhAssessment
{
    public class CoshhAssessmentProfile : Profile
    {
        public CoshhAssessmentProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.CoshhAssessment.CardView.CoshhAssessmentCardViewProfileDTO, CoshhAssessmentModel>()
                .AfterMap<AuditResolver<DTOs.CoshhAssessment.CardView.CoshhAssessmentCardViewProfileDTO, CoshhAssessmentModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<CoshhAssessmentModel, DTOs.CoshhAssessment.List.CoshhAssessmentListProfileDTO>();

            #endregion
        }
    }
}
