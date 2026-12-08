using MediatR;
using Interfaces;
using Application.Modules.AuthorityDelegation.Queries;
using Entities.Models.Response;

namespace Application.Modules.AuthorityDelegation.Handlers
{
    public class GetAuthorityDelegationHandler(IAuthorityDelegation context) : IRequestHandler<GetAuthorityDelegationQuery, Response>
    {
        private readonly IAuthorityDelegation _context = context;

        public async Task<Response> Handle(GetAuthorityDelegationQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetAuthorityDelegation(request.Request);
            return result;
        }
    }
}
