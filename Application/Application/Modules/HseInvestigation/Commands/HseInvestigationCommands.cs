using Entities.Models.HseInvestigation;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.HseInvestigation.CardView;

namespace Application.Modules.HseInvestigation.Commands
{
     public sealed record CreateHseInvestigationCommand(HseInvestigationModel HseInvestigation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHseInvestigationCommand(HseInvestigationModel HseInvestigation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteHseInvestigationCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateHseInvestigationFormCommand(HseInvestigationCardViewProfileDTO hseinvestigation) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHseInvestigationFormCommand(HseInvestigationCardViewProfileDTO hseinvestigation) : IRequest<CreationResponseModel<Int32>>;
}
