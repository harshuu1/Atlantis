using MediatR;
using Interfaces;
using Application.Modules.PermitTypeMaster.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.PermitTypeMaster.Handlers
{
    public class CreatePermitTypeMasterHandler(IPermitTypeMaster context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreatePermitTypeMasterCommand, CreationResponseModel<Int32>>
    {
        private readonly IPermitTypeMaster _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreatePermitTypeMasterCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.PermitTypeMaster, "PermitTypeMaster");
            var result = await _context.CreatePermitTypeMaster(request.PermitTypeMaster);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "PermitTypeMaster", result.Id.ToString()!, request.PermitTypeMaster.CREATEDBY);
                await _auditLog.LogCreateAsync("PermitTypeMaster", result.Id.ToString()!, request.PermitTypeMaster);
            }
            return result!;
        }
    }
}
