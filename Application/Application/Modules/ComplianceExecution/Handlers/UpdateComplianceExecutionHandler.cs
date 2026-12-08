using MediatR;
using Interfaces;
using Application.Modules.ComplianceExecution.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ComplianceExecution.Handlers
{
    public class UpdateComplianceExecutionHandler(IComplianceExecution context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateComplianceExecutionCommand, CreationResponseModel<Int32>>
    {
        private readonly IComplianceExecution _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateComplianceExecutionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ComplianceExecution", request.ComplianceExecution.ID.ToString()!);
            var existingForPerms = await _context.GetComplianceExecutionById(request.ComplianceExecution.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ComplianceExecution, existingForPerms, "ComplianceExecution");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.ComplianceExecution, "CompliancePercent", "ROUND((QuestionsCompliant * 100.0) / MAX(1, QuestionsChecked), 2)", 2);
            var result = await _context.UpdateComplianceExecution(request.ComplianceExecution);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ComplianceExecution", request.ComplianceExecution.ID.ToString()!, existingForPerms, request.ComplianceExecution);
            }
            return result!;
        }
    }
}
