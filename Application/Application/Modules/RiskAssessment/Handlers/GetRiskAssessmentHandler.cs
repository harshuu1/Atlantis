using MediatR;
using Interfaces;
using Application.Modules.RiskAssessment.Queries;
using Entities.Models.Response;

namespace Application.Modules.RiskAssessment.Handlers
{
    public class GetRiskAssessmentHandler(IRiskAssessment context) : IRequestHandler<GetRiskAssessmentQuery, Response>
    {
        private readonly IRiskAssessment _context = context;

        public async Task<Response> Handle(GetRiskAssessmentQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetRiskAssessment(request.Request);
            return result;
        }
    }
}
