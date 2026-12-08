using Entities.Models.ChecklistQuestion;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ChecklistQuestion.CardView;

namespace Application.Modules.ChecklistQuestion.Commands
{
     public sealed record CreateChecklistQuestionCommand(ChecklistQuestionModel ChecklistQuestion) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateChecklistQuestionCommand(ChecklistQuestionModel ChecklistQuestion) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteChecklistQuestionCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateChecklistQuestionFormCommand(ChecklistQuestionCardViewProfileDTO checklistquestion) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateChecklistQuestionFormCommand(ChecklistQuestionCardViewProfileDTO checklistquestion) : IRequest<CreationResponseModel<Int32>>;
}
