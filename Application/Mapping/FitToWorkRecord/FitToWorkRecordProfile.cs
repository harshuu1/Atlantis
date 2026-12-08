using Application.AuditResolver;
using AutoMapper;
using Entities.Models.FitToWorkRecord;

namespace Mappings.FitToWorkRecord
{
    public class FitToWorkRecordProfile : Profile
    {
        public FitToWorkRecordProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.FitToWorkRecord.CardView.FitToWorkRecordCardViewProfileDTO, FitToWorkRecordModel>()
                .AfterMap<AuditResolver<DTOs.FitToWorkRecord.CardView.FitToWorkRecordCardViewProfileDTO, FitToWorkRecordModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<FitToWorkRecordModel, DTOs.FitToWorkRecord.List.FitToWorkRecordListProfileDTO>();

            #endregion
        }
    }
}
