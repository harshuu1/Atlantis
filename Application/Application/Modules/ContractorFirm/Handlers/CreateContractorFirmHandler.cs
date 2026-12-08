using MediatR;
using Interfaces;
using Application.Modules.ContractorFirm.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ContractorFirm.Handlers
{
    public class CreateContractorFirmHandler(IContractorFirm context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateContractorFirmCommand, CreationResponseModel<Int32>>
    {
        private readonly IContractorFirm _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateContractorFirmCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ContractorFirm, "ContractorFirm");
            var result = await _context.CreateContractorFirm(request.ContractorFirm);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ContractorFirm", result.Id.ToString()!, request.ContractorFirm.CREATEDBY);
                await _auditLog.LogCreateAsync("ContractorFirm", result.Id.ToString()!, request.ContractorFirm);
            }
            return result!;
        }
    }
}
