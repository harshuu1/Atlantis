using MediatR;
using Interfaces;
using Entities.Models.AuthorityDelegation;
using Application.Modules.AuthorityDelegation.Queries;

namespace Application.Modules.AuthorityDelegation.Handlers
{
    public class GetAllAuthorityDelegationsHandler(IAuthorityDelegation context, IFieldPermission fieldPermission) : IRequestHandler<GetAllAuthorityDelegationsQuery, IEnumerable<AuthorityDelegationModel>>
    {
        private readonly IAuthorityDelegation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<AuthorityDelegationModel>> Handle(GetAllAuthorityDelegationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllAuthorityDelegation()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "AuthorityDelegation");
            return items;
        }
    }
}
