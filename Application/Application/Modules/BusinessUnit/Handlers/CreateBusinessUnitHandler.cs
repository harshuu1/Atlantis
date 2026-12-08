using MediatR;
using Interfaces;
using Application.Modules.BusinessUnit.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.BusinessUnit.Handlers
{
    public class CreateBusinessUnitHandler(IBusinessUnit context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateBusinessUnitCommand, CreationResponseModel<Int32>>
    {
        private readonly IBusinessUnit _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateBusinessUnitCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.BusinessUnit, "BusinessUnit");
            var result = await _context.CreateBusinessUnit(request.BusinessUnit);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "BusinessUnit", result.Id.ToString()!, request.BusinessUnit.CREATEDBY);
                await _auditLog.LogCreateAsync("BusinessUnit", result.Id.ToString()!, request.BusinessUnit);
            }
            return result!;
        }
    }
}
