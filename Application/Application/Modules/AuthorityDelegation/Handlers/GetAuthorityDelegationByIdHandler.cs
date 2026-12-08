using MediatR;
using Interfaces;
using DTOs.AuthorityDelegation;
using Application.Modules.AuthorityDelegation.Queries;
using Entities.Models.AuthorityDelegation;

namespace Application.Modules.AuthorityDelegation.Handlers
{
    public class GetAuthorityDelegationByIdHandler(IAuthorityDelegation context, IFieldPermission fieldPermission) : IRequestHandler<GetAuthorityDelegationByIdQuery, AuthorityDelegationModel?>
    {
        private readonly IAuthorityDelegation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<AuthorityDelegationModel?> Handle(GetAuthorityDelegationByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetAuthorityDelegationById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "AuthorityDelegation");
            return item;
        }
    }
}
