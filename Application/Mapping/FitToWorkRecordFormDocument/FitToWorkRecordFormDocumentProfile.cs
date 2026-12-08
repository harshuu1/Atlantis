using AutoMapper;
using Application.AuditResolver;
using DTOs.FitToWorkRecordFormDocument;
using Entities.Models.FitToWorkRecord;

namespace Mappings.FitToWorkRecordFormDocument
{
    public class FitToWorkRecordFormDocumentProfile : Profile
    {
        public FitToWorkRecordFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<FitToWorkRecordFormDocumentDTO, FitToWorkRecordFormDocumentModel>()
                .AfterMap<AuditResolver<FitToWorkRecordFormDocumentDTO, FitToWorkRecordFormDocumentModel>>();

             #endregion
        }
    }
}
