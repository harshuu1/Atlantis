using Entities.Models.PermitToWork;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.PermitToWork.CardView;

namespace Application.Modules.PermitToWork.Commands
{
     public sealed record CreatePermitToWorkCommand(PermitToWorkModel PermitToWork) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePermitToWorkCommand(PermitToWorkModel PermitToWork) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeletePermitToWorkCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreatePermitToWorkFormCommand(PermitToWorkCardViewProfileDTO permittowork) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePermitToWorkFormCommand(PermitToWorkCardViewProfileDTO permittowork) : IRequest<CreationResponseModel<Int32>>;
}
