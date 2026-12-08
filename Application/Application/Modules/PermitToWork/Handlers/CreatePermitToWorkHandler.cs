using MediatR;
using Interfaces;
using Application.Modules.PermitToWork.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PermitToWork.Handlers
{
    public class CreatePermitToWorkHandler(IPermitToWork context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreatePermitToWorkCommand, CreationResponseModel<Int32>>
    {
        private readonly IPermitToWork _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreatePermitToWorkCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.PermitToWork, "PermitToWork");
            var result = await _context.CreatePermitToWork(request.PermitToWork);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "PermitToWork", result.Id.ToString()!, request.PermitToWork.CREATEDBY);
                await _auditLog.LogCreateAsync("PermitToWork", result.Id.ToString()!, request.PermitToWork);
            }
            return result!;
        }
    }
}
