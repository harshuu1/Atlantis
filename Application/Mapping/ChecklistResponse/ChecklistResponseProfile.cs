using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ChecklistResponse;

namespace Mappings.ChecklistResponse
{
    public class ChecklistResponseProfile : Profile
    {
        public ChecklistResponseProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ChecklistResponse.CardView.ChecklistResponseCardViewProfileDTO, ChecklistResponseModel>()
                .AfterMap<AuditResolver<DTOs.ChecklistResponse.CardView.ChecklistResponseCardViewProfileDTO, ChecklistResponseModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ChecklistResponseModel, DTOs.ChecklistResponse.List.ChecklistResponseListProfileDTO>();

            #endregion
        }
    }
}
