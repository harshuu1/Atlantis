using MediatR;
using Interfaces;
using Application.Modules.HseLossDetail.Commands;

namespace Application.Modules.HseLossDetail.Handlers
{
    public class DeleteHseLossDetailHandler(IHseLossDetail context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteHseLossDetailCommand, bool>
    {
        private readonly IHseLossDetail _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteHseLossDetailCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("HseLossDetail", request.Id.ToString()!);
            var existingForAudit = await _context.GetHseLossDetailById(request.Id);
            var deleted = await _context.DeleteHseLossDetail(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("HseLossDetail", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("HseLossDetail", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
