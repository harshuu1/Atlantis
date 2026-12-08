using AutoMapper;
using Application.AuditResolver;
using DTOs.HseSafetyAlertFormDocument;
using Entities.Models.HseSafetyAlert;

namespace Mappings.HseSafetyAlertFormDocument
{
    public class HseSafetyAlertFormDocumentProfile : Profile
    {
        public HseSafetyAlertFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<HseSafetyAlertFormDocumentDTO, HseSafetyAlertFormDocumentModel>()
                .AfterMap<AuditResolver<HseSafetyAlertFormDocumentDTO, HseSafetyAlertFormDocumentModel>>();

             #endregion
        }
    }
}
