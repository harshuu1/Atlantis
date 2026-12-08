using Application.AuditResolver;
using AutoMapper;
using Entities.Models.HazardControlItem;

namespace Mappings.HazardControlItem
{
    public class HazardControlItemProfile : Profile
    {
        public HazardControlItemProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.HazardControlItem.CardView.HazardControlItemCardViewProfileDTO, HazardControlItemModel>()
                .AfterMap<AuditResolver<DTOs.HazardControlItem.CardView.HazardControlItemCardViewProfileDTO, HazardControlItemModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<HazardControlItemModel, DTOs.HazardControlItem.List.HazardControlItemListProfileDTO>();

            #endregion
        }
    }
}
