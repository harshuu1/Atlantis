using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ComplianceTemplate;

namespace Mappings.ComplianceTemplate
{
    public class ComplianceTemplateProfile : Profile
    {
        public ComplianceTemplateProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ComplianceTemplate.CardView.ComplianceTemplateCardViewProfileDTO, ComplianceTemplateModel>()
                .AfterMap<AuditResolver<DTOs.ComplianceTemplate.CardView.ComplianceTemplateCardViewProfileDTO, ComplianceTemplateModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ComplianceTemplateModel, DTOs.ComplianceTemplate.List.ComplianceTemplateListProfileDTO>();

            #endregion
        }
    }
}
