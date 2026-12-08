using MediatR;
using Interfaces;
using Application.Modules.RiskMatrixBand.Queries;
using Entities.Models.Response;

namespace Application.Modules.RiskMatrixBand.Handlers
{
    public class GetRiskMatrixBandListProfileHandler(IRiskMatrixBand context) : IRequestHandler<GetRiskMatrixBandListProfileQuery, Response>
    {
        private readonly IRiskMatrixBand _context = context;

        public async Task<Response> Handle(GetRiskMatrixBandListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetRiskMatrixBand_RiskMatrixBandListProfile(request.Request);
            return result;
        }
    }
}
