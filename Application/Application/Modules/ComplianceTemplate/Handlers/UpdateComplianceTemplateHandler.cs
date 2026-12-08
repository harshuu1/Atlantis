using MediatR;
using Interfaces;
using Application.Modules.ComplianceTemplate.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ComplianceTemplate.Handlers
{
    public class UpdateComplianceTemplateHandler(IComplianceTemplate context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateComplianceTemplateCommand, CreationResponseModel<Int32>>
    {
        private readonly IComplianceTemplate _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateComplianceTemplateCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ComplianceTemplate", request.ComplianceTemplate.ID.ToString()!);
            var existingForPerms = await _context.GetComplianceTemplateById(request.ComplianceTemplate.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ComplianceTemplate, existingForPerms, "ComplianceTemplate");
            var result = await _context.UpdateComplianceTemplate(request.ComplianceTemplate);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ComplianceTemplate", request.ComplianceTemplate.ID.ToString()!, existingForPerms, request.ComplianceTemplate);
            }
            return result!;
        }
    }
}
