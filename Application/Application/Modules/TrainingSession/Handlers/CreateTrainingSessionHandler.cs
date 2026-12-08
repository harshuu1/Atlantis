using MediatR;
using Interfaces;
using Application.Modules.TrainingSession.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TrainingSession.Handlers
{
    public class CreateTrainingSessionHandler(ITrainingSession context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateTrainingSessionCommand, CreationResponseModel<Int32>>
    {
        private readonly ITrainingSession _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateTrainingSessionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.TrainingSession, "TrainingSession");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.TrainingSession, "TotalSessionCost", "EnrolledCount * CostPerParticipant", 2);
            var result = await _context.CreateTrainingSession(request.TrainingSession);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "TrainingSession", result.Id.ToString()!, request.TrainingSession.CREATEDBY);
                await _auditLog.LogCreateAsync("TrainingSession", result.Id.ToString()!, request.TrainingSession);
            }
            return result!;
        }
    }
}
