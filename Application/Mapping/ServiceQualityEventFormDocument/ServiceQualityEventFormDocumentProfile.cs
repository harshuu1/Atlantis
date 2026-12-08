using AutoMapper;
using Application.AuditResolver;
using DTOs.ServiceQualityEventFormDocument;
using Entities.Models.ServiceQualityEvent;

namespace Mappings.ServiceQualityEventFormDocument
{
    public class ServiceQualityEventFormDocumentProfile : Profile
    {
        public ServiceQualityEventFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<ServiceQualityEventFormDocumentDTO, ServiceQualityEventFormDocumentModel>()
                .AfterMap<AuditResolver<ServiceQualityEventFormDocumentDTO, ServiceQualityEventFormDocumentModel>>();

             #endregion
        }
    }
}
