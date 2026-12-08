using MediatR;
using Interfaces;
using Entities.Models.ActionPriority;
using Application.Modules.ActionPriority.Queries;

namespace Application.Modules.ActionPriority.Handlers
{
    public class GetAllActionPrioritysHandler(IActionPriority context, IFieldPermission fieldPermission) : IRequestHandler<GetAllActionPrioritysQuery, IEnumerable<ActionPriorityModel>>
    {
        private readonly IActionPriority _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ActionPriorityModel>> Handle(GetAllActionPrioritysQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllActionPriority()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ActionPriority");
            return items;
        }
    }
}
