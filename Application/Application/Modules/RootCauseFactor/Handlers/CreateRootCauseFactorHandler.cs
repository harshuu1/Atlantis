using MediatR;
using Interfaces;
using Application.Modules.RootCauseFactor.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.RootCauseFactor.Handlers
{
    public class CreateRootCauseFactorHandler(IRootCauseFactor context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateRootCauseFactorCommand, CreationResponseModel<Int32>>
    {
        private readonly IRootCauseFactor _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateRootCauseFactorCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.RootCauseFactor, "RootCauseFactor");
            var result = await _context.CreateRootCauseFactor(request.RootCauseFactor);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "RootCauseFactor", result.Id.ToString()!, request.RootCauseFactor.CREATEDBY);
                await _auditLog.LogCreateAsync("RootCauseFactor", result.Id.ToString()!, request.RootCauseFactor);
            }
            return result!;
        }
    }
}
