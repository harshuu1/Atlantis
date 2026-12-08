using Application.AuditResolver;
using AutoMapper;
using Entities.Models.RiskAssessment;

namespace Mappings.RiskAssessment
{
    public class RiskAssessmentProfile : Profile
    {
        public RiskAssessmentProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.RiskAssessment.CardView.RiskAssessmentCardViewProfileDTO, RiskAssessmentModel>()
                .AfterMap<AuditResolver<DTOs.RiskAssessment.CardView.RiskAssessmentCardViewProfileDTO, RiskAssessmentModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<RiskAssessmentModel, DTOs.RiskAssessment.List.RiskAssessmentListProfileDTO>();

            #endregion
        }
    }
}
