using Application.AuditResolver;
using AutoMapper;
using Entities.Models.MeetingCategory;

namespace Mappings.MeetingCategory
{
    public class MeetingCategoryProfile : Profile
    {
        public MeetingCategoryProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.MeetingCategory.CardView.MeetingCategoryCardViewProfileDTO, MeetingCategoryModel>()
                .AfterMap<AuditResolver<DTOs.MeetingCategory.CardView.MeetingCategoryCardViewProfileDTO, MeetingCategoryModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<MeetingCategoryModel, DTOs.MeetingCategory.List.MeetingCategoryListProfileDTO>();

            #endregion
        }
    }
}
