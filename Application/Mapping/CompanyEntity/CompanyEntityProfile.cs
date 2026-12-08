using Application.AuditResolver;
using AutoMapper;
using Entities.Models.CompanyEntity;

namespace Mappings.CompanyEntity
{
    public class CompanyEntityProfile : Profile
    {
        public CompanyEntityProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.CompanyEntity.CardView.CompanyEntityCardViewProfileDTO, CompanyEntityModel>()
                .AfterMap<AuditResolver<DTOs.CompanyEntity.CardView.CompanyEntityCardViewProfileDTO, CompanyEntityModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<CompanyEntityModel, DTOs.CompanyEntity.List.CompanyEntityListProfileDTO>();

            #endregion
        }
    }
}
