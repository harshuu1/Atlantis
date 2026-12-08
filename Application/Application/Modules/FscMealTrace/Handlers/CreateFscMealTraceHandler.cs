using MediatR;
using Interfaces;
using Application.Modules.FscMealTrace.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FscMealTrace.Handlers
{
    public class CreateFscMealTraceHandler(IFscMealTrace context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateFscMealTraceCommand, CreationResponseModel<Int32>>
    {
        private readonly IFscMealTrace _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateFscMealTraceCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.FscMealTrace, "FscMealTrace");
            var result = await _context.CreateFscMealTrace(request.FscMealTrace);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "FscMealTrace", result.Id.ToString()!, request.FscMealTrace.CREATEDBY);
                await _auditLog.LogCreateAsync("FscMealTrace", result.Id.ToString()!, request.FscMealTrace);
            }
            return result!;
        }
    }
}
