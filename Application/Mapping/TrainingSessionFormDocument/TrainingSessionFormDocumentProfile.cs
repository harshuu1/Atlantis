using AutoMapper;
using Application.AuditResolver;
using DTOs.TrainingSessionFormDocument;
using Entities.Models.TrainingSession;

namespace Mappings.TrainingSessionFormDocument
{
    public class TrainingSessionFormDocumentProfile : Profile
    {
        public TrainingSessionFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<TrainingSessionFormDocumentDTO, TrainingSessionFormDocumentModel>()
                .AfterMap<AuditResolver<TrainingSessionFormDocumentDTO, TrainingSessionFormDocumentModel>>();

             #endregion
        }
    }
}
