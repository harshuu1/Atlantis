using MediatR;
using Interfaces;
using Application.Modules.CompanyEntity.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.CompanyEntity.Handlers
{
    public class UpdateCompanyEntityHandler(ICompanyEntity context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateCompanyEntityCommand, CreationResponseModel<Int32>>
    {
        private readonly ICompanyEntity _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateCompanyEntityCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("CompanyEntity", request.CompanyEntity.ID.ToString()!);
            var existingForPerms = await _context.GetCompanyEntityById(request.CompanyEntity.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.CompanyEntity, existingForPerms, "CompanyEntity");
            var result = await _context.UpdateCompanyEntity(request.CompanyEntity);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("CompanyEntity", request.CompanyEntity.ID.ToString()!, existingForPerms, request.CompanyEntity);
            }
            return result!;
        }
    }
}
