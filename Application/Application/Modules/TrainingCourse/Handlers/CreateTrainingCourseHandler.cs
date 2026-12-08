using MediatR;
using Interfaces;
using Application.Modules.TrainingCourse.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TrainingCourse.Handlers
{
    public class CreateTrainingCourseHandler(ITrainingCourse context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateTrainingCourseCommand, CreationResponseModel<Int32>>
    {
        private readonly ITrainingCourse _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateTrainingCourseCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.TrainingCourse, "TrainingCourse");
            var result = await _context.CreateTrainingCourse(request.TrainingCourse);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "TrainingCourse", result.Id.ToString()!, request.TrainingCourse.CREATEDBY);
                await _auditLog.LogCreateAsync("TrainingCourse", result.Id.ToString()!, request.TrainingCourse);
            }
            return result!;
        }
    }
}
