using AutoMapper;
using Application.AuditResolver;
using DTOs.ChangeManagementFormDocument;
using Entities.Models.ChangeManagement;

namespace Mappings.ChangeManagementFormDocument
{
    public class ChangeManagementFormDocumentProfile : Profile
    {
        public ChangeManagementFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<ChangeManagementFormDocumentDTO, ChangeManagementFormDocumentModel>()
                .AfterMap<AuditResolver<ChangeManagementFormDocumentDTO, ChangeManagementFormDocumentModel>>();

             #endregion
        }
    }
}
