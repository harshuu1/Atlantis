using Entities.Models.ActionItem;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ActionItem.CardView;

namespace Application.Modules.ActionItem.Commands
{
     public sealed record CreateActionItemCommand(ActionItemModel ActionItem) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateActionItemCommand(ActionItemModel ActionItem) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteActionItemCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateActionItemFormCommand(ActionItemCardViewProfileDTO actionitem) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateActionItemFormCommand(ActionItemCardViewProfileDTO actionitem) : IRequest<CreationResponseModel<Int32>>;
}
