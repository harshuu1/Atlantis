using MediatR;
using Interfaces;
using Application.Modules.TrainingParticipant.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TrainingParticipant.Handlers
{
    public class UpdateTrainingParticipantHandler(ITrainingParticipant context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateTrainingParticipantCommand, CreationResponseModel<Int32>>
    {
        private readonly ITrainingParticipant _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTrainingParticipantCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("TrainingParticipant", request.TrainingParticipant.ID.ToString()!);
            var existingForPerms = await _context.GetTrainingParticipantById(request.TrainingParticipant.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.TrainingParticipant, existingForPerms, "TrainingParticipant");
            var result = await _context.UpdateTrainingParticipant(request.TrainingParticipant);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("TrainingParticipant", request.TrainingParticipant.ID.ToString()!, existingForPerms, request.TrainingParticipant);
            }
            return result!;
        }
    }
}
