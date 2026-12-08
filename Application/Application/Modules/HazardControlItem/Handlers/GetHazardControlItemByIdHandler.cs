using MediatR;
using Interfaces;
using DTOs.HazardControlItem;
using Application.Modules.HazardControlItem.Queries;
using Entities.Models.HazardControlItem;

namespace Application.Modules.HazardControlItem.Handlers
{
    public class GetHazardControlItemByIdHandler(IHazardControlItem context, IFieldPermission fieldPermission) : IRequestHandler<GetHazardControlItemByIdQuery, HazardControlItemModel?>
    {
        private readonly IHazardControlItem _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<HazardControlItemModel?> Handle(GetHazardControlItemByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetHazardControlItemById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "HazardControlItem");
            return item;
        }
    }
}
