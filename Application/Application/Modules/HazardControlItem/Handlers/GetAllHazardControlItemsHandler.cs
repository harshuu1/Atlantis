using MediatR;
using Interfaces;
using Entities.Models.HazardControlItem;
using Application.Modules.HazardControlItem.Queries;

namespace Application.Modules.HazardControlItem.Handlers
{
    public class GetAllHazardControlItemsHandler(IHazardControlItem context, IFieldPermission fieldPermission) : IRequestHandler<GetAllHazardControlItemsQuery, IEnumerable<HazardControlItemModel>>
    {
        private readonly IHazardControlItem _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<HazardControlItemModel>> Handle(GetAllHazardControlItemsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllHazardControlItem()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "HazardControlItem");
            return items;
        }
    }
}
