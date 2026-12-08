using MediatR;
using Interfaces;
using Application.Modules.ChecklistResponse.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ChecklistResponse.Handlers
{
    public class CreateChecklistResponseHandler(IChecklistResponse context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateChecklistResponseCommand, CreationResponseModel<Int32>>
    {
        private readonly IChecklistResponse _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateChecklistResponseCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ChecklistResponse, "ChecklistResponse");
            var result = await _context.CreateChecklistResponse(request.ChecklistResponse);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ChecklistResponse", result.Id.ToString()!, request.ChecklistResponse.CREATEDBY);
                await _auditLog.LogCreateAsync("ChecklistResponse", result.Id.ToString()!, request.ChecklistResponse);
            }
            return result!;
        }
    }
}
