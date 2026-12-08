using AutoMapper;
using Application.AuditResolver;
using DTOs.JourneyPlanFormDocument;
using Entities.Models.JourneyPlan;

namespace Mappings.JourneyPlanFormDocument
{
    public class JourneyPlanFormDocumentProfile : Profile
    {
        public JourneyPlanFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<JourneyPlanFormDocumentDTO, JourneyPlanFormDocumentModel>()
                .AfterMap<AuditResolver<JourneyPlanFormDocumentDTO, JourneyPlanFormDocumentModel>>();

             #endregion
        }
    }
}
