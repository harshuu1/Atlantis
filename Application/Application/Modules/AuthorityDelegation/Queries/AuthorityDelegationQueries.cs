using DTOs.AuthorityDelegation;
using Entities.Models.AuthorityDelegation;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.AuthorityDelegation.Queries
{
     public sealed record GetAllAuthorityDelegationsQuery() : IRequest<IEnumerable<AuthorityDelegationModel>>;
     public sealed record GetAuthorityDelegationByIdQuery(Int32 Id) : IRequest<AuthorityDelegationModel?>;
     public sealed record GetAuthorityDelegationQuery(Request Request) : IRequest<Response>;
     public sealed record GetAuthorityDelegationListProfileQuery(Request Request) : IRequest<Response>;
}
