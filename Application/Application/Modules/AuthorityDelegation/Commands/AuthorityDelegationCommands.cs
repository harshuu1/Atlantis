using Entities.Models.AuthorityDelegation;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.AuthorityDelegation.CardView;

namespace Application.Modules.AuthorityDelegation.Commands
{
     public sealed record CreateAuthorityDelegationCommand(AuthorityDelegationModel AuthorityDelegation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAuthorityDelegationCommand(AuthorityDelegationModel AuthorityDelegation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteAuthorityDelegationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateAuthorityDelegationFormCommand(AuthorityDelegationCardViewProfileDTO authoritydelegation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateAuthorityDelegationFormCommand(AuthorityDelegationCardViewProfileDTO authoritydelegation) : IRequest<CreationResponseModel<Int32>>;
}
