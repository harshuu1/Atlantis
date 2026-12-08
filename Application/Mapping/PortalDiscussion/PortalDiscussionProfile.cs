using Application.AuditResolver;
using AutoMapper;
using Entities.Models.PortalDiscussion;

namespace Mappings.PortalDiscussion
{
    public class PortalDiscussionProfile : Profile
    {
        public PortalDiscussionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.PortalDiscussion.CardView.PortalDiscussionCardViewProfileDTO, PortalDiscussionModel>()
                .AfterMap<AuditResolver<DTOs.PortalDiscussion.CardView.PortalDiscussionCardViewProfileDTO, PortalDiscussionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<PortalDiscussionModel, DTOs.PortalDiscussion.List.PortalDiscussionListProfileDTO>();

            #endregion
        }
    }
}
