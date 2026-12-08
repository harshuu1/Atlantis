using Application.AuditResolver;
using AutoMapper;
using Entities.Models.AuthorityDelegation;

namespace Mappings.AuthorityDelegation
{
    public class AuthorityDelegationProfile : Profile
    {
        public AuthorityDelegationProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.AuthorityDelegation.CardView.AuthorityDelegationCardViewProfileDTO, AuthorityDelegationModel>()
                .AfterMap<AuditResolver<DTOs.AuthorityDelegation.CardView.AuthorityDelegationCardViewProfileDTO, AuthorityDelegationModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<AuthorityDelegationModel, DTOs.AuthorityDelegation.List.AuthorityDelegationListProfileDTO>();

            #endregion
        }
    }
}
