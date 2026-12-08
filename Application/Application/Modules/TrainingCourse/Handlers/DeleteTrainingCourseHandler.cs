using MediatR;
using Interfaces;
using Application.Modules.TrainingCourse.Commands;

namespace Application.Modules.TrainingCourse.Handlers
{
    public class DeleteTrainingCourseHandler(ITrainingCourse context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteTrainingCourseCommand, bool>
    {
        private readonly ITrainingCourse _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteTrainingCourseCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("TrainingCourse", request.Id.ToString()!);
            var existingForAudit = await _context.GetTrainingCourseById(request.Id);
            var deleted = await _context.DeleteTrainingCourse(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("TrainingCourse", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("TrainingCourse", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
