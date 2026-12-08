using MediatR;
using Interfaces;
using Application.Modules.TrainingParticipant.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.TrainingParticipant.Handlers
{
    public class CreateTrainingParticipantHandler(ITrainingParticipant context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateTrainingParticipantCommand, CreationResponseModel<Int32>>
    {
        private readonly ITrainingParticipant _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateTrainingParticipantCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.TrainingParticipant, "TrainingParticipant");
            var result = await _context.CreateTrainingParticipant(request.TrainingParticipant);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "TrainingParticipant", result.Id.ToString()!, request.TrainingParticipant.CREATEDBY);
                await _auditLog.LogCreateAsync("TrainingParticipant", result.Id.ToString()!, request.TrainingParticipant);
            }
            return result!;
        }
    }
}
