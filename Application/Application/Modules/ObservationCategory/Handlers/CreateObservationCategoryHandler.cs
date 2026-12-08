using MediatR;
using Interfaces;
using Application.Modules.ObservationCategory.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ObservationCategory.Handlers
{
    public class CreateObservationCategoryHandler(IObservationCategory context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateObservationCategoryCommand, CreationResponseModel<Int32>>
    {
        private readonly IObservationCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateObservationCategoryCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ObservationCategory, "ObservationCategory");
            var result = await _context.CreateObservationCategory(request.ObservationCategory);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ObservationCategory", result.Id.ToString()!, request.ObservationCategory.CREATEDBY);
                await _auditLog.LogCreateAsync("ObservationCategory", result.Id.ToString()!, request.ObservationCategory);
            }
            return result!;
        }
    }
}
