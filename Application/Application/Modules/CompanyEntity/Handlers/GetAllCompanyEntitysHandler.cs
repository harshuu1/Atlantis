using MediatR;
using Interfaces;
using Entities.Models.CompanyEntity;
using Application.Modules.CompanyEntity.Queries;

namespace Application.Modules.CompanyEntity.Handlers
{
    public class GetAllCompanyEntitysHandler(ICompanyEntity context, IFieldPermission fieldPermission) : IRequestHandler<GetAllCompanyEntitysQuery, IEnumerable<CompanyEntityModel>>
    {
        private readonly ICompanyEntity _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<CompanyEntityModel>> Handle(GetAllCompanyEntitysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllCompanyEntity()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "CompanyEntity");
            return items;
        }
    }
}
