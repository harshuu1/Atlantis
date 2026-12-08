using MediatR;
using Interfaces;
using Application.Modules.MedicalClinicLog.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.MedicalClinicLog.Handlers
{
    public class UpdateMedicalClinicLogHandler(IMedicalClinicLog context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateMedicalClinicLogCommand, CreationResponseModel<Int32>>
    {
        private readonly IMedicalClinicLog _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateMedicalClinicLogCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("MedicalClinicLog", request.MedicalClinicLog.ID.ToString()!);
            var existingForPerms = await _context.GetMedicalClinicLogById(request.MedicalClinicLog.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.MedicalClinicLog, existingForPerms, "MedicalClinicLog");
            var result = await _context.UpdateMedicalClinicLog(request.MedicalClinicLog);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("MedicalClinicLog", request.MedicalClinicLog.ID.ToString()!, existingForPerms, request.MedicalClinicLog);
            }
            return result!;
        }
    }
}
