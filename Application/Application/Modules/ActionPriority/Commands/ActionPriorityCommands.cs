using Entities.Models.ActionPriority;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ActionPriority.CardView;

namespace Application.Modules.ActionPriority.Commands
{
     public sealed record CreateActionPriorityCommand(ActionPriorityModel ActionPriority) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateActionPriorityCommand(ActionPriorityModel ActionPriority) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteActionPriorityCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateActionPriorityFormCommand(ActionPriorityCardViewProfileDTO actionpriority) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateActionPriorityFormCommand(ActionPriorityCardViewProfileDTO actionpriority) : IRequest<CreationResponseModel<Int32>>;
}
