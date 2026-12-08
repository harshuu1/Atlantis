using MediatR;
using Interfaces;
using Application.Modules.OperationalMetricsSheet.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.OperationalMetricsSheet.Handlers
{
    public class UpdateOperationalMetricsSheetHandler(IOperationalMetricsSheet context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateOperationalMetricsSheetCommand, CreationResponseModel<Int32>>
    {
        private readonly IOperationalMetricsSheet _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateOperationalMetricsSheetCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("OperationalMetricsSheet", request.OperationalMetricsSheet.ID.ToString()!);
            var existingForPerms = await _context.GetOperationalMetricsSheetById(request.OperationalMetricsSheet.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.OperationalMetricsSheet, existingForPerms, "OperationalMetricsSheet");
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.OperationalMetricsSheet, "CalculatedLtifr", "ROUND((LostTimeCases * 1000000.0) / MAX(1, ManHoursWorked), 2)", 2);
            Entities.Helpers.FormulaEvaluator.ApplyToModel(request.OperationalMetricsSheet, "CalculatedTrcf", "ROUND((RecordableCases * 1000000.0) / MAX(1, ManHoursWorked), 2)", 2);
            var result = await _context.UpdateOperationalMetricsSheet(request.OperationalMetricsSheet);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("OperationalMetricsSheet", request.OperationalMetricsSheet.ID.ToString()!, existingForPerms, request.OperationalMetricsSheet);
            }
            return result!;
        }
    }
}
