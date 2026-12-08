using MediatR;
using Interfaces;
using Entities.Models.ObservationCategory;
using Application.Modules.ObservationCategory.Queries;

namespace Application.Modules.ObservationCategory.Handlers
{
    public class GetAllObservationCategorysHandler(IObservationCategory context, IFieldPermission fieldPermission) : IRequestHandler<GetAllObservationCategorysQuery, IEnumerable<ObservationCategoryModel>>
    {
        private readonly IObservationCategory _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ObservationCategoryModel>> Handle(GetAllObservationCategorysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllObservationCategory()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ObservationCategory");
            return items;
        }
    }
}
