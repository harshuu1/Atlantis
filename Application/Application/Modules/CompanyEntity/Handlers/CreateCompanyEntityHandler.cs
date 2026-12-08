using MediatR;
using Interfaces;
using Application.Modules.CompanyEntity.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.CompanyEntity.Handlers
{
    public class CreateCompanyEntityHandler(ICompanyEntity context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateCompanyEntityCommand, CreationResponseModel<Int32>>
    {
        private readonly ICompanyEntity _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateCompanyEntityCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.CompanyEntity, "CompanyEntity");
            var result = await _context.CreateCompanyEntity(request.CompanyEntity);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "CompanyEntity", result.Id.ToString()!, request.CompanyEntity.CREATEDBY);
                await _auditLog.LogCreateAsync("CompanyEntity", result.Id.ToString()!, request.CompanyEntity);
            }
            return result!;
        }
    }
}
