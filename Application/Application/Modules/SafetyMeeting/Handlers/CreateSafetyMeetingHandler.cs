using MediatR;
using Interfaces;
using Application.Modules.SafetyMeeting.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.SafetyMeeting.Handlers
{
    public class CreateSafetyMeetingHandler(ISafetyMeeting context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateSafetyMeetingCommand, CreationResponseModel<Int32>>
    {
        private readonly ISafetyMeeting _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateSafetyMeetingCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.SafetyMeeting, "SafetyMeeting");
            var result = await _context.CreateSafetyMeeting(request.SafetyMeeting);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "SafetyMeeting", result.Id.ToString()!, request.SafetyMeeting.CREATEDBY);
                await _auditLog.LogCreateAsync("SafetyMeeting", result.Id.ToString()!, request.SafetyMeeting);
            }
            return result!;
        }
    }
}
