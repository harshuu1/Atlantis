using MediatR;
using Interfaces;
using Application.Modules.MedicalClinicLog.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.MedicalClinicLog.Handlers
{
    public class CreateMedicalClinicLogHandler(IMedicalClinicLog context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateMedicalClinicLogCommand, CreationResponseModel<Int32>>
    {
        private readonly IMedicalClinicLog _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateMedicalClinicLogCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.MedicalClinicLog, "MedicalClinicLog");
            var result = await _context.CreateMedicalClinicLog(request.MedicalClinicLog);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "MedicalClinicLog", result.Id.ToString()!, request.MedicalClinicLog.CREATEDBY);
                await _auditLog.LogCreateAsync("MedicalClinicLog", result.Id.ToString()!, request.MedicalClinicLog);
            }
            return result!;
        }
    }
}
