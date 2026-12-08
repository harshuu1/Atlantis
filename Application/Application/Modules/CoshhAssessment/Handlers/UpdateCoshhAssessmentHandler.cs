using MediatR;
using Interfaces;
using Application.Modules.CoshhAssessment.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.CoshhAssessment.Handlers
{
    public class UpdateCoshhAssessmentHandler(ICoshhAssessment context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateCoshhAssessmentCommand, CreationResponseModel<Int32>>
    {
        private readonly ICoshhAssessment _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCoshhAssessmentCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("CoshhAssessment", request.CoshhAssessment.ID.ToString()!);
            var existingForPerms = await _context.GetCoshhAssessmentById(request.CoshhAssessment.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.CoshhAssessment, existingForPerms, "CoshhAssessment");
            var result = await _context.UpdateCoshhAssessment(request.CoshhAssessment);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("CoshhAssessment", request.CoshhAssessment.ID.ToString()!, existingForPerms, request.CoshhAssessment);
            }
            return result!;
        }
    }
}
