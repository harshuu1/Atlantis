using MediatR;
using Interfaces;
using Entities.Models.ChecklistQuestion;
using Application.Modules.ChecklistQuestion.Queries;

namespace Application.Modules.ChecklistQuestion.Handlers
{
    public class GetAllChecklistQuestionsHandler(IChecklistQuestion context, IFieldPermission fieldPermission) : IRequestHandler<GetAllChecklistQuestionsQuery, IEnumerable<ChecklistQuestionModel>>
    {
        private readonly IChecklistQuestion _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ChecklistQuestionModel>> Handle(GetAllChecklistQuestionsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllChecklistQuestion()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ChecklistQuestion");
            return items;
        }
    }
}
