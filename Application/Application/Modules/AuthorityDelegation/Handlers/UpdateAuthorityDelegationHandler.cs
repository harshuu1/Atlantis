using MediatR;
using Interfaces;
using Application.Modules.AuthorityDelegation.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.AuthorityDelegation.Handlers
{
    public class UpdateAuthorityDelegationHandler(IAuthorityDelegation context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateAuthorityDelegationCommand, CreationResponseModel<Int32>>
    {
        private readonly IAuthorityDelegation _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateAuthorityDelegationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("AuthorityDelegation", request.AuthorityDelegation.ID.ToString()!);
            var existingForPerms = await _context.GetAuthorityDelegationById(request.AuthorityDelegation.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.AuthorityDelegation, existingForPerms, "AuthorityDelegation");
            var result = await _context.UpdateAuthorityDelegation(request.AuthorityDelegation);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("AuthorityDelegation", request.AuthorityDelegation.ID.ToString()!, existingForPerms, request.AuthorityDelegation);
            }
            return result!;
        }
    }
}
