using MediatR;
using Interfaces;
using Application.Modules.CoshhAssessment.Commands;

namespace Application.Modules.CoshhAssessment.Handlers
{
    public class DeleteCoshhAssessmentHandler(ICoshhAssessment context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteCoshhAssessmentCommand, bool>
    {
        private readonly ICoshhAssessment _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteCoshhAssessmentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("CoshhAssessment", request.Id.ToString()!);
            var existingForAudit = await _context.GetCoshhAssessmentById(request.Id);
            var deleted = await _context.DeleteCoshhAssessment(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("CoshhAssessment", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("CoshhAssessment", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
