using MediatR;
using Interfaces;
using Application.Modules.ChecklistQuestion.Queries;
using Entities.Models.Response;

namespace Application.Modules.ChecklistQuestion.Handlers
{
    public class GetChecklistQuestionHandler(IChecklistQuestion context) : IRequestHandler<GetChecklistQuestionQuery, Response>
    {
        private readonly IChecklistQuestion _context = context;

        public async Task<Response> Handle(GetChecklistQuestionQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetChecklistQuestion(request.Request);
            return result;
        }
    }
}
