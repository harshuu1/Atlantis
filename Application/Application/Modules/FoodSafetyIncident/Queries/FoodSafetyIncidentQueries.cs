using DTOs.FoodSafetyIncident;
using Entities.Models.FoodSafetyIncident;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.FoodSafetyIncident.Queries
{
     public sealed record GetAllFoodSafetyIncidentsQuery() : IRequest<IEnumerable<FoodSafetyIncidentModel>>;
     public sealed record GetFoodSafetyIncidentByIdQuery(Int32 Id) : IRequest<FoodSafetyIncidentModel?>;
     public sealed record GetFoodSafetyIncidentQuery(Request Request) : IRequest<Response>;
     public sealed record GetFoodSafetyIncidentListProfileQuery(Request Request) : IRequest<Response>;
}
