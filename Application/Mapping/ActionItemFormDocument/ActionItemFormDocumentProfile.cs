using AutoMapper;
using Application.AuditResolver;
using DTOs.ActionItemFormDocument;
using Entities.Models.ActionItem;

namespace Mappings.ActionItemFormDocument
{
    public class ActionItemFormDocumentProfile : Profile
    {
        public ActionItemFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<ActionItemFormDocumentDTO, ActionItemFormDocumentModel>()
                .AfterMap<AuditResolver<ActionItemFormDocumentDTO, ActionItemFormDocumentModel>>();

             #endregion
        }
    }
}
