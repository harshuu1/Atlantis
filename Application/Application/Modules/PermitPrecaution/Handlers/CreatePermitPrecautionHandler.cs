using MediatR;
using Interfaces;
using Application.Modules.PermitPrecaution.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PermitPrecaution.Handlers
{
    public class CreatePermitPrecautionHandler(IPermitPrecaution context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreatePermitPrecautionCommand, CreationResponseModel<Int32>>
    {
        private readonly IPermitPrecaution _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreatePermitPrecautionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.PermitPrecaution, "PermitPrecaution");
            var result = await _context.CreatePermitPrecaution(request.PermitPrecaution);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "PermitPrecaution", result.Id.ToString()!, request.PermitPrecaution.CREATEDBY);
                await _auditLog.LogCreateAsync("PermitPrecaution", result.Id.ToString()!, request.PermitPrecaution);
            }
            return result!;
        }
    }
}
