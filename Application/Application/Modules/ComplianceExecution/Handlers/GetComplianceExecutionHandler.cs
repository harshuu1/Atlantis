using MediatR;
using Interfaces;
using Application.Modules.ComplianceExecution.Queries;
using Entities.Models.Response;

namespace Application.Modules.ComplianceExecution.Handlers
{
    public class GetComplianceExecutionHandler(IComplianceExecution context) : IRequestHandler<GetComplianceExecutionQuery, Response>
    {
        private readonly IComplianceExecution _context = context;

        public async Task<Response> Handle(GetComplianceExecutionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetComplianceExecution(request.Request);
            return result;
        }
    }
}
