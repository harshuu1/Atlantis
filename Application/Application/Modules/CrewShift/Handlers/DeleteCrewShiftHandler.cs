using MediatR;
using Interfaces;
using Application.Modules.CrewShift.Commands;

namespace Application.Modules.CrewShift.Handlers
{
    public class DeleteCrewShiftHandler(ICrewShift context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteCrewShiftCommand, bool>
    {
        private readonly ICrewShift _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteCrewShiftCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("CrewShift", request.Id.ToString()!);
            var existingForAudit = await _context.GetCrewShiftById(request.Id);
            var deleted = await _context.DeleteCrewShift(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("CrewShift", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("CrewShift", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
