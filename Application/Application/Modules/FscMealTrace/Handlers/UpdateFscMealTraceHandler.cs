using MediatR;
using Interfaces;
using Application.Modules.FscMealTrace.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FscMealTrace.Handlers
{
    public class UpdateFscMealTraceHandler(IFscMealTrace context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateFscMealTraceCommand, CreationResponseModel<Int32>>
    {
        private readonly IFscMealTrace _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFscMealTraceCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("FscMealTrace", request.FscMealTrace.ID.ToString()!);
            var existingForPerms = await _context.GetFscMealTraceById(request.FscMealTrace.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.FscMealTrace, existingForPerms, "FscMealTrace");
            var result = await _context.UpdateFscMealTrace(request.FscMealTrace);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("FscMealTrace", request.FscMealTrace.ID.ToString()!, existingForPerms, request.FscMealTrace);
            }
            return result!;
        }
    }
}
