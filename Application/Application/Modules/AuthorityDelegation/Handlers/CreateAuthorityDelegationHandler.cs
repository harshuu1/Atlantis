using MediatR;
using Interfaces;
using Application.Modules.AuthorityDelegation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AuthorityDelegation.Handlers
{
    public class CreateAuthorityDelegationHandler(IAuthorityDelegation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateAuthorityDelegationCommand, CreationResponseModel<Int32>>
    {
        private readonly IAuthorityDelegation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateAuthorityDelegationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.AuthorityDelegation, "AuthorityDelegation");
            var result = await _context.CreateAuthorityDelegation(request.AuthorityDelegation);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "AuthorityDelegation", result.Id.ToString()!, request.AuthorityDelegation.CREATEDBY);
                await _auditLog.LogCreateAsync("AuthorityDelegation", result.Id.ToString()!, request.AuthorityDelegation);
            }
            return result!;
        }
    }
}
