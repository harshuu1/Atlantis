using MediatR;
using Interfaces;
using Application.Modules.WorkLocation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.WorkLocation.Handlers
{
    public class CreateWorkLocationHandler(IWorkLocation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateWorkLocationCommand, CreationResponseModel<Int32>>
    {
        private readonly IWorkLocation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateWorkLocationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.WorkLocation, "WorkLocation");
            var result = await _context.CreateWorkLocation(request.WorkLocation);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "WorkLocation", result.Id.ToString()!, request.WorkLocation.CREATEDBY);
                await _auditLog.LogCreateAsync("WorkLocation", result.Id.ToString()!, request.WorkLocation);
            }
            return result!;
        }
    }
}
