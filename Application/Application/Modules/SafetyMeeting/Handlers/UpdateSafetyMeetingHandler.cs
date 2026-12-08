using MediatR;
using Interfaces;
using Application.Modules.SafetyMeeting.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.SafetyMeeting.Handlers
{
    public class UpdateSafetyMeetingHandler(ISafetyMeeting context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateSafetyMeetingCommand, CreationResponseModel<Int32>>
    {
        private readonly ISafetyMeeting _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateSafetyMeetingCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("SafetyMeeting", request.SafetyMeeting.ID.ToString()!);
            var existingForPerms = await _context.GetSafetyMeetingById(request.SafetyMeeting.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.SafetyMeeting, existingForPerms, "SafetyMeeting");
            var result = await _context.UpdateSafetyMeeting(request.SafetyMeeting);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("SafetyMeeting", request.SafetyMeeting.ID.ToString()!, existingForPerms, request.SafetyMeeting);
            }
            return result!;
        }
    }
}
