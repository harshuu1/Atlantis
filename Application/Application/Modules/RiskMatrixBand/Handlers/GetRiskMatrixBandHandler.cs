using MediatR;
using Interfaces;
using Application.Modules.RiskMatrixBand.Queries;
using Entities.Models.Response;

namespace Application.Modules.RiskMatrixBand.Handlers
{
    public class GetRiskMatrixBandHandler(IRiskMatrixBand context) : IRequestHandler<GetRiskMatrixBandQuery, Response>
    {
        private readonly IRiskMatrixBand _context = context;

        public async Task<Response> Handle(GetRiskMatrixBandQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetRiskMatrixBand(request.Request);
            return result;
        }
    }
}
