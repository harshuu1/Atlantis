using MediatR;
using Interfaces;
using Application.Modules.TrainingSession.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TrainingSession.Handlers
{
    public class UpdateTrainingSessionHandler(ITrainingSession context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateTrainingSessionCommand, CreationResponseModel<Int32>>
    {
        private readonly ITrainingSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateTrainingSessionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("TrainingSession", request.TrainingSession.ID.ToString()!);
            var existingForPerms = await _context.GetTrainingSessionById(request.TrainingSession.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.TrainingSession, existingForPerms, "TrainingSession");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.TrainingSession, "TotalSessionCost", "EnrolledCount * CostPerParticipant", 2);
            var result = await _context.UpdateTrainingSession(request.TrainingSession);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("TrainingSession", request.TrainingSession.ID.ToString()!, existingForPerms, request.TrainingSession);
            }
            return result!;
        }
    }
}
