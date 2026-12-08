using Entities.Models.RiskMatrixBand;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.RiskMatrixBand.CardView;

namespace Application.Modules.RiskMatrixBand.Commands
{
     public sealed record CreateRiskMatrixBandCommand(RiskMatrixBandModel RiskMatrixBand) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateRiskMatrixBandCommand(RiskMatrixBandModel RiskMatrixBand) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteRiskMatrixBandCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateRiskMatrixBandFormCommand(RiskMatrixBandCardViewProfileDTO riskmatrixband) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateRiskMatrixBandFormCommand(RiskMatrixBandCardViewProfileDTO riskmatrixband) : IRequest<CreationResponseModel<Int32>>;
}
