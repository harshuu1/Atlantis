using MediatR;
using Interfaces;
using Application.Modules.CoshhAssessment.Queries;
using Entities.Models.Response;

namespace Application.Modules.CoshhAssessment.Handlers
{
    public class GetCoshhAssessmentHandler(ICoshhAssessment context) : IRequestHandler<GetCoshhAssessmentQuery, Response>
    {
        private readonly ICoshhAssessment _context = context;

        public async Task<Response> Handle(GetCoshhAssessmentQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetCoshhAssessment(request.Request);
            return result;
        }
    }
}
