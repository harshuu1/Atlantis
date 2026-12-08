using Entities.Models.PermitPrecaution;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.PermitPrecaution.CardView;

namespace Application.Modules.PermitPrecaution.Commands
{
     public sealed record CreatePermitPrecautionCommand(PermitPrecautionModel PermitPrecaution) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePermitPrecautionCommand(PermitPrecautionModel PermitPrecaution) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeletePermitPrecautionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreatePermitPrecautionFormCommand(PermitPrecautionCardViewProfileDTO permitprecaution) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePermitPrecautionFormCommand(PermitPrecautionCardViewProfileDTO permitprecaution) : IRequest<CreationResponseModel<Int32>>;
}
