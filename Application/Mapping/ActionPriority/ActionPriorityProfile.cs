using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ActionPriority;

namespace Mappings.ActionPriority
{
    public class ActionPriorityProfile : Profile
    {
        public ActionPriorityProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ActionPriority.CardView.ActionPriorityCardViewProfileDTO, ActionPriorityModel>()
                .AfterMap<AuditResolver<DTOs.ActionPriority.CardView.ActionPriorityCardViewProfileDTO, ActionPriorityModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ActionPriorityModel, DTOs.ActionPriority.List.ActionPriorityListProfileDTO>();

            #endregion
        }
    }
}
