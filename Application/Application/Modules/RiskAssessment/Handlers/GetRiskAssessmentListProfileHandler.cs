using MediatR;
using Interfaces;
using Application.Modules.RiskAssessment.Queries;
using Entities.Models.Response;

namespace Application.Modules.RiskAssessment.Handlers
{
    public class GetRiskAssessmentListProfileHandler(IRiskAssessment context) : IRequestHandler<GetRiskAssessmentListProfileQuery, Response>
    {
        private readonly IRiskAssessment _context = context;

        public async Task<Response> Handle(GetRiskAssessmentListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetRiskAssessment_RiskAssessmentListProfile(request.Request);
            return result;
        }
    }
}
