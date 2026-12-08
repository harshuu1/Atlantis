using MediatR;
using Interfaces;
using Application.Modules.ObservationCategory.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ObservationCategory.Handlers
{
    public class UpdateObservationCategoryHandler(IObservationCategory context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateObservationCategoryCommand, CreationResponseModel<Int32>>
    {
        private readonly IObservationCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateObservationCategoryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ObservationCategory", request.ObservationCategory.ID.ToString()!);
            var existingForPerms = await _context.GetObservationCategoryById(request.ObservationCategory.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ObservationCategory, existingForPerms, "ObservationCategory");
            var result = await _context.UpdateObservationCategory(request.ObservationCategory);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ObservationCategory", request.ObservationCategory.ID.ToString()!, existingForPerms, request.ObservationCategory);
            }
            return result!;
        }
    }
}
