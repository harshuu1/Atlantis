using MediatR;
using Interfaces;
using Application.Modules.AuthorityDelegation.Queries;
using Entities.Models.Response;

namespace Application.Modules.AuthorityDelegation.Handlers
{
    public class GetAuthorityDelegationListProfileHandler(IAuthorityDelegation context) : IRequestHandler<GetAuthorityDelegationListProfileQuery, Response>
    {
        private readonly IAuthorityDelegation _context = context;

        public async Task<Response> Handle(GetAuthorityDelegationListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAuthorityDelegation_AuthorityDelegationListProfile(request.Request);
            return result;
        }
    }
}
