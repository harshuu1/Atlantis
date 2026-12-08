using MediatR;
using Interfaces;
using Application.Modules.JourneyPlan.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.JourneyPlan.Handlers
{
    public class CreateJourneyPlanHandler(IJourneyPlan context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateJourneyPlanCommand, CreationResponseModel<Int32>>
    {
        private readonly IJourneyPlan _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateJourneyPlanCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.JourneyPlan, "JourneyPlan");
            var result = await _context.CreateJourneyPlan(request.JourneyPlan);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "JourneyPlan", result.Id.ToString()!, request.JourneyPlan.CREATEDBY);
                await _auditLog.LogCreateAsync("JourneyPlan", result.Id.ToString()!, request.JourneyPlan);
            }
            return result!;
        }
    }
}
