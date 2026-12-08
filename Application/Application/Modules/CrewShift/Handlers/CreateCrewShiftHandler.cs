using MediatR;
using Interfaces;
using Application.Modules.CrewShift.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.CrewShift.Handlers
{
    public class CreateCrewShiftHandler(ICrewShift context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateCrewShiftCommand, CreationResponseModel<Int32>>
    {
        private readonly ICrewShift _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateCrewShiftCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.CrewShift, "CrewShift");
            var result = await _context.CreateCrewShift(request.CrewShift);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "CrewShift", result.Id.ToString()!, request.CrewShift.CREATEDBY);
                await _auditLog.LogCreateAsync("CrewShift", result.Id.ToString()!, request.CrewShift);
            }
            return result!;
        }
    }
}
