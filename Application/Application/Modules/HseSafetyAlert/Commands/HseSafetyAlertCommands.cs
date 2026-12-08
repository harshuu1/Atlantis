using Entities.Models.HseSafetyAlert;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.HseSafetyAlert.CardView;

namespace Application.Modules.HseSafetyAlert.Commands
{
     public sealed record CreateHseSafetyAlertCommand(HseSafetyAlertModel HseSafetyAlert) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHseSafetyAlertCommand(HseSafetyAlertModel HseSafetyAlert) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteHseSafetyAlertCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateHseSafetyAlertFormCommand(HseSafetyAlertCardViewProfileDTO hsesafetyalert) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHseSafetyAlertFormCommand(HseSafetyAlertCardViewProfileDTO hsesafetyalert) : IRequest<CreationResponseModel<Int32>>;
}
