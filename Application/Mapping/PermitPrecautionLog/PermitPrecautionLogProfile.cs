using Application.AuditResolver;
using AutoMapper;
using Entities.Models.PermitPrecautionLog;

namespace Mappings.PermitPrecautionLog
{
    public class PermitPrecautionLogProfile : Profile
    {
        public PermitPrecautionLogProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.PermitPrecautionLog.CardView.PermitPrecautionLogCardViewProfileDTO, PermitPrecautionLogModel>()
                .AfterMap<AuditResolver<DTOs.PermitPrecautionLog.CardView.PermitPrecautionLogCardViewProfileDTO, PermitPrecautionLogModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<PermitPrecautionLogModel, DTOs.PermitPrecautionLog.List.PermitPrecautionLogListProfileDTO>();

            #endregion
        }
    }
}
