using MediatR;
using Interfaces;
using Application.Modules.TrainingParticipant.Commands;

namespace Application.Modules.TrainingParticipant.Handlers
{
    public class DeleteTrainingParticipantHandler(ITrainingParticipant context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteTrainingParticipantCommand, bool>
    {
        private readonly ITrainingParticipant _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteTrainingParticipantCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("TrainingParticipant", request.Id.ToString()!);
            var existingForAudit = await _context.GetTrainingParticipantById(request.Id);
            var deleted = await _context.DeleteTrainingParticipant(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("TrainingParticipant", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("TrainingParticipant", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
