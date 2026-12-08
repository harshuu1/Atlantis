using MediatR;
using Interfaces;
using Application.Modules.MeetingCategory.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.MeetingCategory.Handlers
{
    public class UpdateMeetingCategoryHandler(IMeetingCategory context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateMeetingCategoryCommand, CreationResponseModel<Int32>>
    {
        private readonly IMeetingCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateMeetingCategoryCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("MeetingCategory", request.MeetingCategory.ID.ToString()!);
            var existingForPerms = await _context.GetMeetingCategoryById(request.MeetingCategory.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.MeetingCategory, existingForPerms, "MeetingCategory");
            var result = await _context.UpdateMeetingCategory(request.MeetingCategory);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("MeetingCategory", request.MeetingCategory.ID.ToString()!, existingForPerms, request.MeetingCategory);
            }
            return result!;
        }
    }
}
