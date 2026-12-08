using MediatR;
using Interfaces;
using Application.Modules.JourneyPlan.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.JourneyPlan.Handlers
{
    public class UpdateJourneyPlanHandler(IJourneyPlan context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateJourneyPlanCommand, CreationResponseModel<Int32>>
    {
        private readonly IJourneyPlan _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateJourneyPlanCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("JourneyPlan", request.JourneyPlan.ID.ToString()!);
            var existingForPerms = await _context.GetJourneyPlanById(request.JourneyPlan.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.JourneyPlan, existingForPerms, "JourneyPlan");
            var result = await _context.UpdateJourneyPlan(request.JourneyPlan);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("JourneyPlan", request.JourneyPlan.ID.ToString()!, existingForPerms, request.JourneyPlan);
            }
            return result!;
        }
    }
}
