using MediatR;
using Interfaces;
using Application.Modules.ChecklistQuestion.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ChecklistQuestion.Handlers
{
    public class CreateChecklistQuestionHandler(IChecklistQuestion context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<CreateChecklistQuestionCommand, CreationResponseModel<Int32>>
    {
        private readonly IChecklistQuestion _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(CreateChecklistQuestionCommand request, CancellationToken cancellationToken)
        {
            await _fieldPermission.ApplyCreatePermissionsAsync(request.ChecklistQuestion, "ChecklistQuestion");
            var result = await _context.CreateChecklistQuestion(request.ChecklistQuestion);
            if (result != null && !EqualityComparer<Int32>.Default.Equals(result.Id, default!))
            {
                await _workflow.InitializeWorkflowIfEnabledAsync(0, "ChecklistQuestion", result.Id.ToString()!, request.ChecklistQuestion.CREATEDBY);
                await _auditLog.LogCreateAsync("ChecklistQuestion", result.Id.ToString()!, request.ChecklistQuestion);
            }
            return result!;
        }
    }
}
