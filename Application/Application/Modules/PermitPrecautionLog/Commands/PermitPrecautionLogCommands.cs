using Entities.Models.PermitPrecautionLog;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.PermitPrecautionLog.CardView;

namespace Application.Modules.PermitPrecautionLog.Commands
{
     public sealed record CreatePermitPrecautionLogCommand(PermitPrecautionLogModel PermitPrecautionLog) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePermitPrecautionLogCommand(PermitPrecautionLogModel PermitPrecautionLog) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeletePermitPrecautionLogCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreatePermitPrecautionLogFormCommand(PermitPrecautionLogCardViewProfileDTO permitprecautionlog) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdatePermitPrecautionLogFormCommand(PermitPrecautionLogCardViewProfileDTO permitprecautionlog) : IRequest<CreationResponseModel<Int32>>;
}
