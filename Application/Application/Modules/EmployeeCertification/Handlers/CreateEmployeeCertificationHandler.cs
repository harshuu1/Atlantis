using MediatR;
using Interfaces;
using Application.Modules.EmployeeCertification.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.EmployeeCertification.Handlers
{
    public class CreateEmployeeCertificationHandler(IEmployeeCertification context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateEmployeeCertificationCommand, CreationResponseModel<Int32>>
    {
        private readonly IEmployeeCertification _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateEmployeeCertificationCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.EmployeeCertification, "EmployeeCertification");
            var result = await _context.CreateEmployeeCertification(request.EmployeeCertification);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "EmployeeCertification", result.Id.ToString()!, request.EmployeeCertification.CREATEDBY);
                await _auditLog.LogCreateAsync("EmployeeCertification", result.Id.ToString()!, request.EmployeeCertification);
            }
            return result!;
        }
    }
}
