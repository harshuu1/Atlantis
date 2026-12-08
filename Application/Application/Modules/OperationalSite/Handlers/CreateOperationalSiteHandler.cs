using MediatR;
using Interfaces;
using Application.Modules.OperationalSite.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.OperationalSite.Handlers
{
    public class CreateOperationalSiteHandler(IOperationalSite context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateOperationalSiteCommand, CreationResponseModel<Int32>>
    {
        private readonly IOperationalSite _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateOperationalSiteCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.OperationalSite, "OperationalSite");
            var result = await _context.CreateOperationalSite(request.OperationalSite);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "OperationalSite", result.Id.ToString()!, request.OperationalSite.CREATEDBY);
                await _auditLog.LogCreateAsync("OperationalSite", result.Id.ToString()!, request.OperationalSite);
            }
            return result!;
        }
    }
}
