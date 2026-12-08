using Entities.Models.HseIncident;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.HseIncident.CardView;

namespace Application.Modules.HseIncident.Commands
{
     public sealed record CreateHseIncidentCommand(HseIncidentModel HseIncident) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHseIncidentCommand(HseIncidentModel HseIncident) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteHseIncidentCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateHseIncidentFormCommand(HseIncidentCardViewProfileDTO hseincident) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateHseIncidentFormCommand(HseIncidentCardViewProfileDTO hseincident) : IRequest<CreationResponseModel<Int32>>;
}
