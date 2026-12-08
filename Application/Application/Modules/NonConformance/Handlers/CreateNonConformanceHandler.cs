using MediatR;
using Interfaces;
using Application.Modules.NonConformance.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.NonConformance.Handlers
{
    public class CreateNonConformanceHandler(INonConformance context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateNonConformanceCommand, CreationResponseModel<Int32>>
    {
        private readonly INonConformance _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateNonConformanceCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.NonConformance, "NonConformance");
            var result = await _context.CreateNonConformance(request.NonConformance);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "NonConformance", result.Id.ToString()!, request.NonConformance.CREATEDBY);
                await _auditLog.LogCreateAsync("NonConformance", result.Id.ToString()!, request.NonConformance);
            }
            return result!;
        }
    }
}
