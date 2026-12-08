using MediatR;
using Interfaces;
using Application.Modules.RootCauseFactor.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.RootCauseFactor.Handlers
{
    public class UpdateRootCauseFactorHandler(IRootCauseFactor context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateRootCauseFactorCommand, CreationResponseModel<Int32>>
    {
        private readonly IRootCauseFactor _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateRootCauseFactorCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("RootCauseFactor", request.RootCauseFactor.ID.ToString()!);
            var existingForPerms = await _context.GetRootCauseFactorById(request.RootCauseFactor.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.RootCauseFactor, existingForPerms, "RootCauseFactor");
            var result = await _context.UpdateRootCauseFactor(request.RootCauseFactor);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("RootCauseFactor", request.RootCauseFactor.ID.ToString()!, existingForPerms, request.RootCauseFactor);
            }
            return result!;
        }
    }
}
