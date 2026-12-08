using MediatR;
using Interfaces;
using Application.Modules.ChangeManagement.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ChangeManagement.Handlers
{
    public class CreateChangeManagementHandler(IChangeManagement context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateChangeManagementCommand, CreationResponseModel<Int32>>
    {
        private readonly IChangeManagement _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateChangeManagementCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ChangeManagement, "ChangeManagement");
            var result = await _context.CreateChangeManagement(request.ChangeManagement);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ChangeManagement", result.Id.ToString()!, request.ChangeManagement.CREATEDBY);
                await _auditLog.LogCreateAsync("ChangeManagement", result.Id.ToString()!, request.ChangeManagement);
            }
            return result!;
        }
    }
}
