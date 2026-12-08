using Application.AuditResolver;
using AutoMapper;
using Entities.Models.MeetingMinuteItem;

namespace Mappings.MeetingMinuteItem
{
    public class MeetingMinuteItemProfile : Profile
    {
        public MeetingMinuteItemProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.MeetingMinuteItem.CardView.MeetingMinuteItemCardViewProfileDTO, MeetingMinuteItemModel>()
                .AfterMap<AuditResolver<DTOs.MeetingMinuteItem.CardView.MeetingMinuteItemCardViewProfileDTO, MeetingMinuteItemModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<MeetingMinuteItemModel, DTOs.MeetingMinuteItem.List.MeetingMinuteItemListProfileDTO>();

            #endregion
        }
    }
}
