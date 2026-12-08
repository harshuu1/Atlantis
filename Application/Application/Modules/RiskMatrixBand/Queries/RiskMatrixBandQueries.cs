using DTOs.RiskMatrixBand;
using Entities.Models.RiskMatrixBand;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.RiskMatrixBand.Queries
{
     public sealed record GetAllRiskMatrixBandsQuery() : IRequest<IEnumerable<RiskMatrixBandModel>>;
     public sealed record GetRiskMatrixBandByIdQuery(Int32 Id) : IRequest<RiskMatrixBandModel?>;
     public sealed record GetRiskMatrixBandQuery(Request Request) : IRequest<Response>;
     public sealed record GetRiskMatrixBandListProfileQuery(Request Request) : IRequest<Response>;
}
