using MediatR;
using Interfaces;
using Application.Modules.ChecklistQuestion.Commands;
using Entities.Models.CreationResponse;

namespace Application.Modules.ChecklistQuestion.Handlers
{
    public class UpdateChecklistQuestionHandler(IChecklistQuestion context, IWorkflow workflow, IFieldPermission fieldPermission, IAuditLogInterceptor auditLog) : IRequestHandler<UpdateChecklistQuestionCommand, CreationResponseModel<Int32>>
    {
        private readonly IChecklistQuestion _context = context;
        private readonly IWorkflow _workflow = workflow;
        private readonly IFieldPermission _fieldPermission = fieldPermission;
        private readonly IAuditLogInterceptor _auditLog = auditLog;

        public async Task<CreationResponseModel<Int32>> Handle(UpdateChecklistQuestionCommand request, CancellationToken cancellationToken)
        {
            await _workflow.EnsureRecordEditableAsync("ChecklistQuestion", request.ChecklistQuestion.ID.ToString()!);
            var existingForPerms = await _context.GetChecklistQuestionById(request.ChecklistQuestion.ID);
            await _fieldPermission.ApplyUpdatePermissionsAsync(request.ChecklistQuestion, existingForPerms, "ChecklistQuestion");
            var result = await _context.UpdateChecklistQuestion(request.ChecklistQuestion);
            if (result != null)
            {
                await _auditLog.LogUpdateDeltaAsync("ChecklistQuestion", request.ChecklistQuestion.ID.ToString()!, existingForPerms, request.ChecklistQuestion);
            }
            return result!;
        }
    }
}
