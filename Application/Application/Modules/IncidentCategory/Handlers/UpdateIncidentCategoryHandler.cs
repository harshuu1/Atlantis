using MediatR;
using Interfaces;
using Application.Modules.IncidentCategory.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.IncidentCategory.Handlers
{
    public class UpdateIncidentCategoryHandler(IIncidentCategory context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateIncidentCategoryCommand, CreationResponseModel<Int32>>
    {
        private readonly IIncidentCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateIncidentCategoryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("IncidentCategory", request.IncidentCategory.ID.ToString()!);
            var existingForPerms = await _context.GetIncidentCategoryById(request.IncidentCategory.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.IncidentCategory, existingForPerms, "IncidentCategory");
            var result = await _context.UpdateIncidentCategory(request.IncidentCategory);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("IncidentCategory", request.IncidentCategory.ID.ToString()!, existingForPerms, request.IncidentCategory);
            }
            return result!;
        }
    }
}
