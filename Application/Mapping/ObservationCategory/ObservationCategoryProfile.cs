using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ObservationCategory;

namespace Mappings.ObservationCategory
{
    public class ObservationCategoryProfile : Profile
    {
        public ObservationCategoryProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ObservationCategory.CardView.ObservationCategoryCardViewProfileDTO, ObservationCategoryModel>()
                .AfterMap<AuditResolver<DTOs.ObservationCategory.CardView.ObservationCategoryCardViewProfileDTO, ObservationCategoryModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ObservationCategoryModel, DTOs.ObservationCategory.List.ObservationCategoryListProfileDTO>();

            #endregion
        }
    }
}
