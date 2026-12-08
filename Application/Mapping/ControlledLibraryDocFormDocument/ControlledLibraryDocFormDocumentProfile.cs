using AutoMapper;
using Application.AuditResolver;
using DTOs.ControlledLibraryDocFormDocument;
using Entities.Models.ControlledLibraryDoc;

namespace Mappings.ControlledLibraryDocFormDocument
{
    public class ControlledLibraryDocFormDocumentProfile : Profile
    {
        public ControlledLibraryDocFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<ControlledLibraryDocFormDocumentDTO, ControlledLibraryDocFormDocumentModel>()
                .AfterMap<AuditResolver<ControlledLibraryDocFormDocumentDTO, ControlledLibraryDocFormDocumentModel>>();

             #endregion
        }
    }
}
