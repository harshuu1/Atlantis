using Application.AuditResolver;
using AutoMapper;
using Entities.Models.SafetyMeeting;

namespace Mappings.SafetyMeeting
{
    public class SafetyMeetingProfile : Profile
    {
        public SafetyMeetingProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.SafetyMeeting.CardView.SafetyMeetingCardViewProfileDTO, SafetyMeetingModel>()
                .AfterMap<AuditResolver<DTOs.SafetyMeeting.CardView.SafetyMeetingCardViewProfileDTO, SafetyMeetingModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<SafetyMeetingModel, DTOs.SafetyMeeting.List.SafetyMeetingListProfileDTO>();

            #endregion
        }
    }
}
