using MediatR;
using Interfaces;
using Application.Modules.ComplianceTemplate.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ComplianceTemplate.Handlers
{
    public class CreateComplianceTemplateHandler(IComplianceTemplate context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateComplianceTemplateCommand, CreationResponseModel<Int32>>
    {
        private readonly IComplianceTemplate _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateComplianceTemplateCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ComplianceTemplate, "ComplianceTemplate");
            var result = await _context.CreateComplianceTemplate(request.ComplianceTemplate);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ComplianceTemplate", result.Id.ToString()!, request.ComplianceTemplate.CREATEDBY);
                await _auditLog.LogCreateAsync("ComplianceTemplate", result.Id.ToString()!, request.ComplianceTemplate);
            }
            return result!;
        }
    }
}
