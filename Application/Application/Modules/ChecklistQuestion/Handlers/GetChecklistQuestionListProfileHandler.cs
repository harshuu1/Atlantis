using MediatR;
using Interfaces;
using Application.Modules.ChecklistQuestion.Queries;
using Entities.Models.Response;

namespace Application.Modules.ChecklistQuestion.Handlers
{
    public class GetChecklistQuestionListProfileHandler(IChecklistQuestion context) : IRequestHandler<GetChecklistQuestionListProfileQuery, Response>
    {
        private readonly IChecklistQuestion _context = context;

        public async Task<Response> Handle(GetChecklistQuestionListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetChecklistQuestion_ChecklistQuestionListProfile(request.Request);
            return result;
        }
    }
}
