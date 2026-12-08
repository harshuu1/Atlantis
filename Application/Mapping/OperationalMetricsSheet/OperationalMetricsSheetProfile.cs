using Application.AuditResolver;
using AutoMapper;
using Entities.Models.OperationalMetricsSheet;

namespace Mappings.OperationalMetricsSheet
{
    public class OperationalMetricsSheetProfile : Profile
    {
        public OperationalMetricsSheetProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.OperationalMetricsSheet.CardView.OperationalMetricsSheetCardViewProfileDTO, OperationalMetricsSheetModel>()
                .AfterMap<AuditResolver<DTOs.OperationalMetricsSheet.CardView.OperationalMetricsSheetCardViewProfileDTO, OperationalMetricsSheetModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<OperationalMetricsSheetModel, DTOs.OperationalMetricsSheet.List.OperationalMetricsSheetListProfileDTO>();

            #endregion
        }
    }
}
