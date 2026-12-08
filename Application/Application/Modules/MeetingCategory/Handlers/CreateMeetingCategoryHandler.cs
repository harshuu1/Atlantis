using MediatR;
using Interfaces;
using Application.Modules.MeetingCategory.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.MeetingCategory.Handlers
{
    public class CreateMeetingCategoryHandler(IMeetingCategory context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateMeetingCategoryCommand, CreationResponseModel<Int32>>
    {
        private readonly IMeetingCategory _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateMeetingCategoryCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.MeetingCategory, "MeetingCategory");
            var result = await _context.CreateMeetingCategory(request.MeetingCategory);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "MeetingCategory", result.Id.ToString()!, request.MeetingCategory.CREATEDBY);
                await _auditLog.LogCreateAsync("MeetingCategory", result.Id.ToString()!, request.MeetingCategory);
            }
            return result!;
        }
    }
}
