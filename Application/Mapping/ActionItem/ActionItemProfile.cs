using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ActionItem;

namespace Mappings.ActionItem
{
    public class ActionItemProfile : Profile
    {
        public ActionItemProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ActionItem.CardView.ActionItemCardViewProfileDTO, ActionItemModel>()
                .AfterMap<AuditResolver<DTOs.ActionItem.CardView.ActionItemCardViewProfileDTO, ActionItemModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ActionItemModel, DTOs.ActionItem.List.ActionItemListProfileDTO>();

            #endregion
        }
    }
}
