using Entities.Models.HazardControlItem;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.HazardControlItem.CardView;

namespace Application.Modules.HazardControlItem.Commands
{
     public sealed record CreateHazardControlItemCommand(HazardControlItemModel HazardControlItem) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHazardControlItemCommand(HazardControlItemModel HazardControlItem) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteHazardControlItemCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateHazardControlItemFormCommand(HazardControlItemCardViewProfileDTO hazardcontrolitem) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHazardControlItemFormCommand(HazardControlItemCardViewProfileDTO hazardcontrolitem) : IRequest<CreationResponseModel<Int32>>;
}
