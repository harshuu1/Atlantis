using MediatR;
using Interfaces;
using DTOs.ActionItem;
using Application.Modules.ActionItem.Queries;
using Entities.Models.ActionItem;

namespace Application.Modules.ActionItem.Handlers
{
    public class GetActionItemByIdHandler(IActionItem context, IFieldPermission fieldPermission) : IRequestHandler<GetActionItemByIdQuery, ActionItemModel?>
    {
        private readonly IActionItem _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ActionItemModel?> Handle(GetActionItemByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetActionItemById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ActionItem");
            return item;
        }
    }
}
