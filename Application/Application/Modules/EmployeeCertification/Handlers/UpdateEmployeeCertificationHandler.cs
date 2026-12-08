using MediatR;
using Interfaces;
using Application.Modules.EmployeeCertification.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.EmployeeCertification.Handlers
{
    public class UpdateEmployeeCertificationHandler(IEmployeeCertification context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateEmployeeCertificationCommand, CreationResponseModel<Int32>>
    {
        private readonly IEmployeeCertification _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateEmployeeCertificationCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("EmployeeCertification", request.EmployeeCertification.ID.ToString()!);
            var existingForPerms = await _context.GetEmployeeCertificationById(request.EmployeeCertification.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.EmployeeCertification, existingForPerms, "EmployeeCertification");
            var result = await _context.UpdateEmployeeCertification(request.EmployeeCertification);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("EmployeeCertification", request.EmployeeCertification.ID.ToString()!, existingForPerms, request.EmployeeCertification);
            }
            return result!;
        }
    }
}
