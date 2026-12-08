using Entities.Models.ChecklistResponse;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ChecklistResponse.CardView;

namespace Application.Modules.ChecklistResponse.Commands
{
     public sealed record CreateChecklistResponseCommand(ChecklistResponseModel ChecklistResponse) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateChecklistResponseCommand(ChecklistResponseModel ChecklistResponse) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteChecklistResponseCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateChecklistResponseFormCommand(ChecklistResponseCardViewProfileDTO checklistresponse) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateChecklistResponseFormCommand(ChecklistResponseCardViewProfileDTO checklistresponse) : IRequest<CreationResponseModel<Int32>>;
}
