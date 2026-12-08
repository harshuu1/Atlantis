using AutoMapper;
using Application.AuditResolver;
using DTOs.HseInvestigationFormDocument;
using Entities.Models.HseInvestigation;

namespace Mappings.HseInvestigationFormDocument
{
    public class HseInvestigationFormDocumentProfile : Profile
    {
        public HseInvestigationFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<HseInvestigationFormDocumentDTO, HseInvestigationFormDocumentModel>()
                .AfterMap<AuditResolver<HseInvestigationFormDocumentDTO, HseInvestigationFormDocumentModel>>();

             #endregion
        }
    }
}
