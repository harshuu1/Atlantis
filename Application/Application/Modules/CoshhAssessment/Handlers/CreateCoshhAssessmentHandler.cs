using MediatR;
using Interfaces;
using Application.Modules.CoshhAssessment.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.CoshhAssessment.Handlers
{
    public class CreateCoshhAssessmentHandler(ICoshhAssessment context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateCoshhAssessmentCommand, CreationResponseModel<Int32>>
    {
        private readonly ICoshhAssessment _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateCoshhAssessmentCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.CoshhAssessment, "CoshhAssessment");
            var result = await _context.CreateCoshhAssessment(request.CoshhAssessment);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "CoshhAssessment", result.Id.ToString()!, request.CoshhAssessment.CREATEDBY);
                await _auditLog.LogCreateAsync("CoshhAssessment", result.Id.ToString()!, request.CoshhAssessment);
            }
            return result!;
        }
    }
}
