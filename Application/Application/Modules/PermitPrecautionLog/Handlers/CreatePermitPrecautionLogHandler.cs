using MediatR;
using Interfaces;
using Application.Modules.PermitPrecautionLog.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PermitPrecautionLog.Handlers
{
    public class CreatePermitPrecautionLogHandler(IPermitPrecautionLog context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreatePermitPrecautionLogCommand, CreationResponseModel<Int32>>
    {
        private readonly IPermitPrecautionLog _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreatePermitPrecautionLogCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.PermitPrecautionLog, "PermitPrecautionLog");
            var result = await _context.CreatePermitPrecautionLog(request.PermitPrecautionLog);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "PermitPrecautionLog", result.Id.ToString()!, request.PermitPrecautionLog.CREATEDBY);
                await _auditLog.LogCreateAsync("PermitPrecautionLog", result.Id.ToString()!, request.PermitPrecautionLog);
            }
            return result!;
        }
    }
}
