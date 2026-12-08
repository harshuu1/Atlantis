using AutoMapper;
using Application.AuditResolver;
using DTOs.SafeTrackObservationFormDocument;
using Entities.Models.SafeTrackObservation;

namespace Mappings.SafeTrackObservationFormDocument
{
    public class SafeTrackObservationFormDocumentProfile : Profile
    {
        public SafeTrackObservationFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<SafeTrackObservationFormDocumentDTO, SafeTrackObservationFormDocumentModel>()
                .AfterMap<AuditResolver<SafeTrackObservationFormDocumentDTO, SafeTrackObservationFormDocumentModel>>();

             #endregion
        }
    }
}
