using MediatR;
using Interfaces;
using Application.Modules.ContractorFirm.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ContractorFirm.Handlers
{
    public class UpdateContractorFirmHandler(IContractorFirm context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateContractorFirmCommand, CreationResponseModel<Int32>>
    {
        private readonly IContractorFirm _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateContractorFirmCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ContractorFirm", request.ContractorFirm.ID.ToString()!);
            var existingForPerms = await _context.GetContractorFirmById(request.ContractorFirm.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ContractorFirm, existingForPerms, "ContractorFirm");
            var result = await _context.UpdateContractorFirm(request.ContractorFirm);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ContractorFirm", request.ContractorFirm.ID.ToString()!, existingForPerms, request.ContractorFirm);
            }
            return result!;
        }
    }
}
