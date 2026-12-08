using MediatR;
using Interfaces;
using Entities.Models.IncidentCategory;
using Application.Modules.IncidentCategory.Queries;

namespace Application.Modules.IncidentCategory.Handlers
{
    public class GetAllIncidentCategorysHandler(IIncidentCategory context, IFieldPermission fieldPermission) : IRequestHandler<GetAllIncidentCategorysQuery, IEnumerable<IncidentCategoryModel>>
    {
        private readonly IIncidentCategory _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<IncidentCategoryModel>> Handle(GetAllIncidentCategorysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllIncidentCategory()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "IncidentCategory");
            return items;
        }
    }
}
