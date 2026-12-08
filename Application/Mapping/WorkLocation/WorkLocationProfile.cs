using Application.AuditResolver;
using AutoMapper;
using Entities.Models.WorkLocation;

namespace Mappings.WorkLocation
{
    public class WorkLocationProfile : Profile
    {
        public WorkLocationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.WorkLocation.CardView.WorkLocationCardViewProfileDTO, WorkLocationModel>()
                .AfterMap<AuditResolver<DTOs.WorkLocation.CardView.WorkLocationCardViewProfileDTO, WorkLocationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<WorkLocationModel, DTOs.WorkLocation.List.WorkLocationListProfileDTO>();

            #endregion
        }
    }
}
