using MediatR;
using Interfaces;
using DTOs.ActionPriority;
using Application.Modules.ActionPriority.Queries;
using Entities.Models.ActionPriority;

namespace Application.Modules.ActionPriority.Handlers
{
    public class GetActionPriorityByIdHandler(IActionPriority context, IFieldPermission fieldPermission) : IRequestHandler<GetActionPriorityByIdQuery, ActionPriorityModel?>
    {
        private readonly IActionPriority _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ActionPriorityModel?> Handle(GetActionPriorityByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetActionPriorityById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ActionPriority");
            return item;
        }
    }
}
