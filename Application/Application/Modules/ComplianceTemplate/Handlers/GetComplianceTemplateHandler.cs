using MediatR;
using Interfaces;
using Application.Modules.ComplianceTemplate.Queries;
using Entities.Models.Response;

namespace Application.Modules.ComplianceTemplate.Handlers
{
    public class GetComplianceTemplateHandler(IComplianceTemplate context) : IRequestHandler<GetComplianceTemplateQuery, Response>
    {
        private readonly IComplianceTemplate _context = context;

        public async Task<Response> Handle(GetComplianceTemplateQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetComplianceTemplate(request.Request);
            return result;
        }
    }
}
