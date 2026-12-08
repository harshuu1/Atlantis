using MediatR;
using Interfaces;
using Application.Modules.NonConformance.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.NonConformance.Handlers
{
    public class UpdateNonConformanceHandler(INonConformance context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateNonConformanceCommand, CreationResponseModel<Int32>>
    {
        private readonly INonConformance _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateNonConformanceCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("NonConformance", request.NonConformance.ID.ToString()!);
            var existingForPerms = await _context.GetNonConformanceById(request.NonConformance.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.NonConformance, existingForPerms, "NonConformance");
            var result = await _context.UpdateNonConformance(request.NonConformance);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("NonConformance", request.NonConformance.ID.ToString()!, existingForPerms, request.NonConformance);
            }
            return result!;
        }
    }
}
