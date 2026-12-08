using DTOs.JourneyVehicle;
using Entities.Models.JourneyVehicle;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.JourneyVehicle.Queries
{
     public sealed record GetAllJourneyVehiclesQuery() : IRequest<IEnumerable<JourneyVehicleModel>>;
     public sealed record GetJourneyVehicleByIdQuery(Int32 Id) : IRequest<JourneyVehicleModel?>;
     public sealed record GetJourneyVehicleQuery(Request Request) : IRequest<Response>;
     public sealed record GetJourneyVehicleListProfileQuery(Request Request) : IRequest<Response>;
}
