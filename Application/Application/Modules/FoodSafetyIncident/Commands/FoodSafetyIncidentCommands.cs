using Entities.Models.FoodSafetyIncident;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.FoodSafetyIncident.CardView;

namespace Application.Modules.FoodSafetyIncident.Commands
{
     public sealed record CreateFoodSafetyIncidentCommand(FoodSafetyIncidentModel FoodSafetyIncident) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFoodSafetyIncidentCommand(FoodSafetyIncidentModel FoodSafetyIncident) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteFoodSafetyIncidentCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateFoodSafetyIncidentFormCommand(FoodSafetyIncidentCardViewProfileDTO foodsafetyincident) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateFoodSafetyIncidentFormCommand(FoodSafetyIncidentCardViewProfileDTO foodsafetyincident) : IRequest<CreationResponseModel<Int32>>;
}
