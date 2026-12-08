using MediatR;
using Interfaces;
using DTOs.ChecklistQuestion;
using Application.Modules.ChecklistQuestion.Queries;
using Entities.Models.ChecklistQuestion;

namespace Application.Modules.ChecklistQuestion.Handlers
{
    public class GetChecklistQuestionByIdHandler(IChecklistQuestion context, IFieldPermission fieldPermission) : IRequestHandler<GetChecklistQuestionByIdQuery, ChecklistQuestionModel?>
    {
        private readonly IChecklistQuestion _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ChecklistQuestionModel?> Handle(GetChecklistQuestionByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetChecklistQuestionById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ChecklistQuestion");
            return item;
        }
    }
}
