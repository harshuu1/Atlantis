using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ControlledLibraryDoc;

namespace Mappings.ControlledLibraryDoc
{
    public class ControlledLibraryDocProfile : Profile
    {
        public ControlledLibraryDocProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ControlledLibraryDoc.CardView.ControlledLibraryDocCardViewProfileDTO, ControlledLibraryDocModel>()
                .AfterMap<AuditResolver<DTOs.ControlledLibraryDoc.CardView.ControlledLibraryDocCardViewProfileDTO, ControlledLibraryDocModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ControlledLibraryDocModel, DTOs.ControlledLibraryDoc.List.ControlledLibraryDocListProfileDTO>();

            #endregion
        }
    }
}
