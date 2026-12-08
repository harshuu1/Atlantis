using MediatR;
using Interfaces;
using Application.Modules.OperationalMetricsSheet.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.OperationalMetricsSheet.Handlers
{
    public class CreateOperationalMetricsSheetHandler(IOperationalMetricsSheet context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateOperationalMetricsSheetCommand, CreationResponseModel<Int32>>
    {
        private readonly IOperationalMetricsSheet _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateOperationalMetricsSheetCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.OperationalMetricsSheet, "OperationalMetricsSheet");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.OperationalMetricsSheet, "CalculatedLtifr", "ROUND((LostTimeCases * 1000000.0) / MAX(1, ManHoursWorked), 2)", 2);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.OperationalMetricsSheet, "CalculatedTrcf", "ROUND((RecordableCases * 1000000.0) / MAX(1, ManHoursWorked), 2)", 2);
            var result = await _context.CreateOperationalMetricsSheet(request.OperationalMetricsSheet);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "OperationalMetricsSheet", result.Id.ToString()!, request.OperationalMetricsSheet.CREATEDBY);
                await _auditLog.LogCreateAsync("OperationalMetricsSheet", result.Id.ToString()!, request.OperationalMetricsSheet);
            }
            return result!;
        }
    }
}
