using MediatR;
using Interfaces;
using DTOs.ComplianceExecution;
using Application.Modules.ComplianceExecution.Queries;
using Entities.Models.ComplianceExecution;

namespace Application.Modules.ComplianceExecution.Handlers
{
    public class GetComplianceExecutionByIdHandler(IComplianceExecution context, IFieldPermission fieldPermission) : IRequestHandler<GetComplianceExecutionByIdQuery, ComplianceExecutionModel?>
    {
        private readonly IComplianceExecution _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ComplianceExecutionModel?> Handle(GetComplianceExecutionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetComplianceExecutionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ComplianceExecution");
            return item;
        }
    }
}
