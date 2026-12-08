using MediatR;
using Interfaces;
using Application.Modules.RiskMatrixBand.Commands;

namespace Application.Modules.RiskMatrixBand.Handlers
{
    public class DeleteRiskMatrixBandHandler(IRiskMatrixBand context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteRiskMatrixBandCommand, bool>
    {
        private readonly IRiskMatrixBand _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteRiskMatrixBandCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("RiskMatrixBand", request.Id.ToString()!);
            var existingForAudit = await _context.GetRiskMatrixBandById(request.Id);
            var deleted = await _context.DeleteRiskMatrixBand(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("RiskMatrixBand", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("RiskMatrixBand", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
