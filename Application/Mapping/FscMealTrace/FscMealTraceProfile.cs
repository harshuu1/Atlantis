using Application.AuditResolver;
using AutoMapper;
using Entities.Models.FscMealTrace;

namespace Mappings.FscMealTrace
{
    public class FscMealTraceProfile : Profile
    {
        public FscMealTraceProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.FscMealTrace.CardView.FscMealTraceCardViewProfileDTO, FscMealTraceModel>()
                .AfterMap<AuditResolver<DTOs.FscMealTrace.CardView.FscMealTraceCardViewProfileDTO, FscMealTraceModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<FscMealTraceModel, DTOs.FscMealTrace.List.FscMealTraceListProfileDTO>();

            #endregion
        }
    }
}
