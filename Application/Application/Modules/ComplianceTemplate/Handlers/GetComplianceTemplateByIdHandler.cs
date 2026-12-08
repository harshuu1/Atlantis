using MediatR;
using Interfaces;
using DTOs.ComplianceTemplate;
using Application.Modules.ComplianceTemplate.Queries;
using Entities.Models.ComplianceTemplate;

namespace Application.Modules.ComplianceTemplate.Handlers
{
    public class GetComplianceTemplateByIdHandler(IComplianceTemplate context, IFieldPermission fieldPermission) : IRequestHandler<GetComplianceTemplateByIdQuery, ComplianceTemplateModel?>
    {
        private readonly IComplianceTemplate _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ComplianceTemplateModel?> Handle(GetComplianceTemplateByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetComplianceTemplateById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ComplianceTemplate");
            return item;
        }
    }
}
