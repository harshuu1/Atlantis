using MediatR;
using Interfaces;
using Application.Modules.ContractorFirm.Commands;

namespace Application.Modules.ContractorFirm.Handlers
{
    public class DeleteContractorFirmHandler(IContractorFirm context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteContractorFirmCommand, bool>
    {
        private readonly IContractorFirm _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteContractorFirmCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("ContractorFirm", request.Id.ToString()!);
            var existingForAudit = await _context.GetContractorFirmById(request.Id);
            var deleted = await _context.DeleteContractorFirm(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("ContractorFirm", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("ContractorFirm", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
