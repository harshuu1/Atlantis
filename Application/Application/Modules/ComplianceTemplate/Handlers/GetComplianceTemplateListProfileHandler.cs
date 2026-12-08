using MediatR;
using Interfaces;
using Application.Modules.ComplianceTemplate.Queries;
using Entities.Models.Response;

namespace Application.Modules.ComplianceTemplate.Handlers
{
    public class GetComplianceTemplateListProfileHandler(IComplianceTemplate context) : IRequestHandler<GetComplianceTemplateListProfileQuery, Response>
    {
        private readonly IComplianceTemplate _context = context;

        public async Task<Response> Handle(GetComplianceTemplateListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetComplianceTemplate_ComplianceTemplateListProfile(request.Request);
            return result;
        }
    }
}
