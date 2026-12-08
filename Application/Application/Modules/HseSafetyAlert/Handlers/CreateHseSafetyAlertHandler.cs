using MediatR;
using Interfaces;
using Application.Modules.HseSafetyAlert.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.HseSafetyAlert.Handlers
{
    public class CreateHseSafetyAlertHandler(IHseSafetyAlert context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateHseSafetyAlertCommand, CreationResponseModel<Int32>>
    {
        private readonly IHseSafetyAlert _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateHseSafetyAlertCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.HseSafetyAlert, "HseSafetyAlert");
            var result = await _context.CreateHseSafetyAlert(request.HseSafetyAlert);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "HseSafetyAlert", result.Id.ToString()!, request.HseSafetyAlert.CREATEDBY);
                await _auditLog.LogCreateAsync("HseSafetyAlert", result.Id.ToString()!, request.HseSafetyAlert);
            }
            return result!;
        }
    }
}
