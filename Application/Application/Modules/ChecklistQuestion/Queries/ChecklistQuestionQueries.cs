using DTOs.ChecklistQuestion;
using Entities.Models.ChecklistQuestion;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ChecklistQuestion.Queries
{
     public sealed record GetAllChecklistQuestionsQuery() : IRequest<IEnumerable<ChecklistQuestionModel>>;
     public sealed record GetChecklistQuestionByIdQuery(Int32 Id) : IRequest<ChecklistQuestionModel?>;
     public sealed record GetChecklistQuestionQuery(Request Request) : IRequest<Response>;
     public sealed record GetChecklistQuestionListProfileQuery(Request Request) : IRequest<Response>;
}
