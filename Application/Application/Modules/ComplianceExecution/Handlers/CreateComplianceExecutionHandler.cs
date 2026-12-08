using MediatR;
using Interfaces;
using Application.Modules.ComplianceExecution.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ComplianceExecution.Handlers
{
    public class CreateComplianceExecutionHandler(IComplianceExecution context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateComplianceExecutionCommand, CreationResponseModel<Int32>>
    {
        private readonly IComplianceExecution _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateComplianceExecutionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ComplianceExecution, "ComplianceExecution");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.ComplianceExecution, "CompliancePercent", "ROUND((QuestionsCompliant * 100.0) / MAX(1, QuestionsChecked), 2)", 2);
            var result = await _context.CreateComplianceExecution(request.ComplianceExecution);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ComplianceExecution", result.Id.ToString()!, request.ComplianceExecution.CREATEDBY);
                await _auditLog.LogCreateAsync("ComplianceExecution", result.Id.ToString()!, request.ComplianceExecution);
            }
            return result!;
        }
    }
}
