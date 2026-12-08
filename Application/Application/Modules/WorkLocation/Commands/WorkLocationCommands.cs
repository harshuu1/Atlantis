using Entities.Models.WorkLocation;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.WorkLocation.CardView;

namespace Application.Modules.WorkLocation.Commands
{
     public sealed record CreateWorkLocationCommand(WorkLocationModel WorkLocation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateWorkLocationCommand(WorkLocationModel WorkLocation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteWorkLocationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateWorkLocationFormCommand(WorkLocationCardViewProfileDTO worklocation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateWorkLocationFormCommand(WorkLocationCardViewProfileDTO worklocation) : IRequest<CreationResponseModel<Int32>>;
}
