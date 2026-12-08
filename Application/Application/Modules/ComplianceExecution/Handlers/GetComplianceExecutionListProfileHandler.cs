using MediatR;
using Interfaces;
using Application.Modules.ComplianceExecution.Queries;
using Entities.Models.Response;

namespace Application.Modules.ComplianceExecution.Handlers
{
    public class GetComplianceExecutionListProfileHandler(IComplianceExecution context) : IRequestHandler<GetComplianceExecutionListProfileQuery, Response>
    {
        private readonly IComplianceExecution _context = context;

        public async Task<Response> Handle(GetComplianceExecutionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetComplianceExecution_ComplianceExecutionListProfile(request.Request);
            return result;
        }
    }
}
