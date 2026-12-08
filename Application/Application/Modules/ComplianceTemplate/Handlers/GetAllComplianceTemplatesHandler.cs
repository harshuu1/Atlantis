using MediatR;
using Interfaces;
using Entities.Models.ComplianceTemplate;
using Application.Modules.ComplianceTemplate.Queries;

namespace Application.Modules.ComplianceTemplate.Handlers
{
    public class GetAllComplianceTemplatesHandler(IComplianceTemplate context, IFieldPermission fieldPermission) : IRequestHandler<GetAllComplianceTemplatesQuery, IEnumerable<ComplianceTemplateModel>>
    {
        private readonly IComplianceTemplate _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ComplianceTemplateModel>> Handle(GetAllComplianceTemplatesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllComplianceTemplate()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ComplianceTemplate");
            return items;
        }
    }
}
