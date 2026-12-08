using MediatR;
using Interfaces;
using Application.Modules.FitToWorkRecord.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FitToWorkRecord.Handlers
{
    public class CreateFitToWorkRecordHandler(IFitToWorkRecord context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateFitToWorkRecordCommand, CreationResponseModel<Int32>>
    {
        private readonly IFitToWorkRecord _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateFitToWorkRecordCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.FitToWorkRecord, "FitToWorkRecord");
            var result = await _context.CreateFitToWorkRecord(request.FitToWorkRecord);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "FitToWorkRecord", result.Id.ToString()!, request.FitToWorkRecord.CREATEDBY);
                await _auditLog.LogCreateAsync("FitToWorkRecord", result.Id.ToString()!, request.FitToWorkRecord);
            }
            return result!;
        }
    }
}
