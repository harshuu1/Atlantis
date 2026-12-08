using MediatR;
using Interfaces;
using Application.Modules.IncidentCategory.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.IncidentCategory.Handlers
{
    public class CreateIncidentCategoryHandler(IIncidentCategory context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateIncidentCategoryCommand, CreationResponseModel<Int32>>
    {
        private readonly IIncidentCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateIncidentCategoryCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.IncidentCategory, "IncidentCategory");
            var result = await _context.CreateIncidentCategory(request.IncidentCategory);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "IncidentCategory", result.Id.ToString()!, request.IncidentCategory.CREATEDBY);
                await _auditLog.LogCreateAsync("IncidentCategory", result.Id.ToString()!, request.IncidentCategory);
            }
            return result!;
        }
    }
}
