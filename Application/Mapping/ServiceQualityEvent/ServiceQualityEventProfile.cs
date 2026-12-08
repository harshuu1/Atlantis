using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ServiceQualityEvent;

namespace Mappings.ServiceQualityEvent
{
    public class ServiceQualityEventProfile : Profile
    {
        public ServiceQualityEventProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ServiceQualityEvent.CardView.ServiceQualityEventCardViewProfileDTO, ServiceQualityEventModel>()
                .AfterMap<AuditResolver<DTOs.ServiceQualityEvent.CardView.ServiceQualityEventCardViewProfileDTO, ServiceQualityEventModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ServiceQualityEventModel, DTOs.ServiceQualityEvent.List.ServiceQualityEventListProfileDTO>();

            #endregion
        }
    }
}
