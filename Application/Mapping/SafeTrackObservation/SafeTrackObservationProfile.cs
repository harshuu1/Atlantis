using Application.AuditResolver;
using AutoMapper;
using Entities.Models.SafeTrackObservation;

namespace Mappings.SafeTrackObservation
{
    public class SafeTrackObservationProfile : Profile
    {
        public SafeTrackObservationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.SafeTrackObservation.CardView.SafeTrackObservationCardViewProfileDTO, SafeTrackObservationModel>()
                .AfterMap<AuditResolver<DTOs.SafeTrackObservation.CardView.SafeTrackObservationCardViewProfileDTO, SafeTrackObservationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<SafeTrackObservationModel, DTOs.SafeTrackObservation.List.SafeTrackObservationListProfileDTO>();

            #endregion
        }
    }
}
