using AutoMapper;
using Application.AuditResolver;
using DTOs.HseIncidentFormDocument;
using Entities.Models.HseIncident;

namespace Mappings.HseIncidentFormDocument
{
    public class HseIncidentFormDocumentProfile : Profile
    {
        public HseIncidentFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<HseIncidentFormDocumentDTO, HseIncidentFormDocumentModel>()
                .AfterMap<AuditResolver<HseIncidentFormDocumentDTO, HseIncidentFormDocumentModel>>();

             #endregion
        }
    }
}
