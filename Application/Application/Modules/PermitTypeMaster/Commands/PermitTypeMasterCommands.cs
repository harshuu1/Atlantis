using Entities.Models.PermitTypeMaster;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.PermitTypeMaster.CardView;

namespace Application.Modules.PermitTypeMaster.Commands
{
     public sealed record CreatePermitTypeMasterCommand(PermitTypeMasterModel PermitTypeMaster) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePermitTypeMasterCommand(PermitTypeMasterModel PermitTypeMaster) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeletePermitTypeMasterCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreatePermitTypeMasterFormCommand(PermitTypeMasterCardViewProfileDTO permittypemaster) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePermitTypeMasterFormCommand(PermitTypeMasterCardViewProfileDTO permittypemaster) : IRequest<CreationResponseModel<Int32>>;
}
