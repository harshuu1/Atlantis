using Entities.Models.JourneyVehicle;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.JourneyVehicle.CardView;

namespace Application.Modules.JourneyVehicle.Commands
{
     public sealed record CreateJourneyVehicleCommand(JourneyVehicleModel JourneyVehicle) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateJourneyVehicleCommand(JourneyVehicleModel JourneyVehicle) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteJourneyVehicleCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateJourneyVehicleFormCommand(JourneyVehicleCardViewProfileDTO journeyvehicle) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateJourneyVehicleFormCommand(JourneyVehicleCardViewProfileDTO journeyvehicle) : IRequest<CreationResponseModel<Int32>>;
}
