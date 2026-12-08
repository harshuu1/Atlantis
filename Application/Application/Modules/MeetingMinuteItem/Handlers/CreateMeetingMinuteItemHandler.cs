using MediatR;
using Interfaces;
using Application.Modules.MeetingMinuteItem.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.MeetingMinuteItem.Handlers
{
    public class CreateMeetingMinuteItemHandler(IMeetingMinuteItem context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateMeetingMinuteItemCommand, CreationResponseModel<Int32>>
    {
        private readonly IMeetingMinuteItem _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateMeetingMinuteItemCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.MeetingMinuteItem, "MeetingMinuteItem");
            var result = await _context.CreateMeetingMinuteItem(request.MeetingMinuteItem);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "MeetingMinuteItem", result.Id.ToString()!, request.MeetingMinuteItem.CREATEDBY);
                await _auditLog.LogCreateAsync("MeetingMinuteItem", result.Id.ToString()!, request.MeetingMinuteItem);
            }
            return result!;
        }
    }
}
