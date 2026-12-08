using MediatR;
using Interfaces;
using Application.Modules.CoshhAssessment.Queries;
using Entities.Models.Response;

namespace Application.Modules.CoshhAssessment.Handlers
{
    public class GetCoshhAssessmentListProfileHandler(ICoshhAssessment context) : IRequestHandler<GetCoshhAssessmentListProfileQuery, Response>
    {
        private readonly ICoshhAssessment _context = context;

        public async Task<Response> Handle(GetCoshhAssessmentListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCoshhAssessment_CoshhAssessmentListProfile(request.Request);
            return result;
        }
    }
}
