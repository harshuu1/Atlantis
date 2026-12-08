using MediatR;
using Interfaces;
using Entities.Models.ActionItem;
using Application.Modules.ActionItem.Queries;

namespace Application.Modules.ActionItem.Handlers
{
    public class GetAllActionItemsHandler(IActionItem context, IFieldPermission fieldPermission) : IRequestHandler<GetAllActionItemsQuery, IEnumerable<ActionItemModel>>
    {
        private readonly IActionItem _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ActionItemModel>> Handle(GetAllActionItemsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllActionItem()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ActionItem");
            return items;
        }
    }
}
