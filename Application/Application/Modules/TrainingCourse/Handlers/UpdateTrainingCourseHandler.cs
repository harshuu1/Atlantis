using MediatR;
using Interfaces;
using Application.Modules.TrainingCourse.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TrainingCourse.Handlers
{
    public class UpdateTrainingCourseHandler(ITrainingCourse context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateTrainingCourseCommand, CreationResponseModel<Int32>>
    {
        private readonly ITrainingCourse _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTrainingCourseCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("TrainingCourse", request.TrainingCourse.ID.ToString()!);
            var existingForPerms = await _context.GetTrainingCourseById(request.TrainingCourse.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.TrainingCourse, existingForPerms, "TrainingCourse");
            var result = await _context.UpdateTrainingCourse(request.TrainingCourse);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("TrainingCourse", request.TrainingCourse.ID.ToString()!, existingForPerms, request.TrainingCourse);
            }
            return result!;
        }
    }
}
