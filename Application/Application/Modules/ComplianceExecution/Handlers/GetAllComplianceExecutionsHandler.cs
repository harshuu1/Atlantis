using MediatR;
using Interfaces;
using Entities.Models.ComplianceExecution;
using Application.Modules.ComplianceExecution.Queries;

namespace Application.Modules.ComplianceExecution.Handlers
{
    public class GetAllComplianceExecutionsHandler(IComplianceExecution context, IFieldPermission fieldPermission) : IRequestHandler<GetAllComplianceExecutionsQuery, IEnumerable<ComplianceExecutionModel>>
    {
        private readonly IComplianceExecution _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ComplianceExecutionModel>> Handle(GetAllComplianceExecutionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllComplianceExecution()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ComplianceExecution");
            return items;
        }
    }
}
