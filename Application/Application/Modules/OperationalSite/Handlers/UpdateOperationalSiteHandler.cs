using MediatR;
using Interfaces;
using Application.Modules.OperationalSite.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.OperationalSite.Handlers
{
    public class UpdateOperationalSiteHandler(IOperationalSite context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateOperationalSiteCommand, CreationResponseModel<Int32>>
    {
        private readonly IOperationalSite _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateOperationalSiteCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("OperationalSite", request.OperationalSite.ID.ToString()!);
            var existingForPerms = await _context.GetOperationalSiteById(request.OperationalSite.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.OperationalSite, existingForPerms, "OperationalSite");
            var result = await _context.UpdateOperationalSite(request.OperationalSite);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("OperationalSite", request.OperationalSite.ID.ToString()!, existingForPerms, request.OperationalSite);
            }
            return result!;
        }
    }
}
