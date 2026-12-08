using MediatR;
using Interfaces;
using Application.Modules.MeetingMinuteItem.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.MeetingMinuteItem.Handlers
{
    public class UpdateMeetingMinuteItemHandler(IMeetingMinuteItem context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateMeetingMinuteItemCommand, CreationResponseModel<Int32>>
    {
        private readonly IMeetingMinuteItem _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateMeetingMinuteItemCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("MeetingMinuteItem", request.MeetingMinuteItem.ID.ToString()!);
            var existingForPerms = await _context.GetMeetingMinuteItemById(request.MeetingMinuteItem.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.MeetingMinuteItem, existingForPerms, "MeetingMinuteItem");
            var result = await _context.UpdateMeetingMinuteItem(request.MeetingMinuteItem);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("MeetingMinuteItem", request.MeetingMinuteItem.ID.ToString()!, existingForPerms, request.MeetingMinuteItem);
            }
            return result!;
        }
    }
}
