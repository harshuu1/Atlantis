using Application.AuditResolver;
using AutoMapper;
using Entities.Models.IncidentCategory;

namespace Mappings.IncidentCategory
{
    public class IncidentCategoryProfile : Profile
    {
        public IncidentCategoryProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.IncidentCategory.CardView.IncidentCategoryCardViewProfileDTO, IncidentCategoryModel>()
                .AfterMap<AuditResolver<DTOs.IncidentCategory.CardView.IncidentCategoryCardViewProfileDTO, IncidentCategoryModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<IncidentCategoryModel, DTOs.IncidentCategory.List.IncidentCategoryListProfileDTO>();

            #endregion
        }
    }
}
