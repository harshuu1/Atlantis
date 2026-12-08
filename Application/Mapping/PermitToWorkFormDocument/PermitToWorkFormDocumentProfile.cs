using AutoMapper;
using Application.AuditResolver;
using DTOs.PermitToWorkFormDocument;
using Entities.Models.PermitToWork;

namespace Mappings.PermitToWorkFormDocument
{
    public class PermitToWorkFormDocumentProfile : Profile
    {
        public PermitToWorkFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<PermitToWorkFormDocumentDTO, PermitToWorkFormDocumentModel>()
                .AfterMap<AuditResolver<PermitToWorkFormDocumentDTO, PermitToWorkFormDocumentModel>>();

             #endregion
        }
    }
}
