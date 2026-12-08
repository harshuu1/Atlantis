using MediatR;
using Interfaces;
using Application.Modules.MedicalClinicLog.Commands;

namespace Application.Modules.MedicalClinicLog.Handlers
{
    public class DeleteMedicalClinicLogHandler(IMedicalClinicLog context, IWorkflow workflow, IAuditLogInterceptor auditLog) : IRequestHandler<DeleteMedicalClinicLogCommand, bool>
    {
        private readonly IMedicalClinicLog _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<bool> Handle(DeleteMedicalClinicLogCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordDeletableAsync("MedicalClinicLog", request.Id.ToString()!);
            var existingForAudit = await _context.GetMedicalClinicLogById(request.Id);
            var deleted = await _context.DeleteMedicalClinicLog(request.Id);
            if (deleted)
            {
                await _workflow.CleanupWorkflowInstanceAsync("MedicalClinicLog", request.Id.ToString()!);
                await _auditLog.LogDeleteAsync("MedicalClinicLog", request.Id.ToString()!, existingForAudit);
            }
            return deleted;
        }
    }
}
