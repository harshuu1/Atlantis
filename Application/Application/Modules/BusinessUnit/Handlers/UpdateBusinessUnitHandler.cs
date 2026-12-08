using MediatR;
using Interfaces;
using Application.Modules.BusinessUnit.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.BusinessUnit.Handlers
{
    public class UpdateBusinessUnitHandler(IBusinessUnit context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateBusinessUnitCommand, CreationResponseModel<Int32>>
    {
        private readonly IBusinessUnit _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateBusinessUnitCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("BusinessUnit", request.BusinessUnit.ID.ToString()!);
            var existingForPerms = await _context.GetBusinessUnitById(request.BusinessUnit.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.BusinessUnit, existingForPerms, "BusinessUnit");
            var result = await _context.UpdateBusinessUnit(request.BusinessUnit);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("BusinessUnit", request.BusinessUnit.ID.ToString()!, existingForPerms, request.BusinessUnit);
            }
            return result!;
        }
    }
}
