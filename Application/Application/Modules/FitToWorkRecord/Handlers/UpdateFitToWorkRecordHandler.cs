using MediatR;
using Interfaces;
using Application.Modules.FitToWorkRecord.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.FitToWorkRecord.Handlers
{
    public class UpdateFitToWorkRecordHandler(IFitToWorkRecord context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateFitToWorkRecordCommand, CreationResponseModel<Int32>>
    {
        private readonly IFitToWorkRecord _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateFitToWorkRecordCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("FitToWorkRecord", request.FitToWorkRecord.ID.ToString()!);
            var existingForPerms = await _context.GetFitToWorkRecordById(request.FitToWorkRecord.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.FitToWorkRecord, existingForPerms, "FitToWorkRecord");
            var result = await _context.UpdateFitToWorkRecord(request.FitToWorkRecord);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("FitToWorkRecord", request.FitToWorkRecord.ID.ToString()!, existingForPerms, request.FitToWorkRecord);
            }
            return result!;
        }
    }
}
