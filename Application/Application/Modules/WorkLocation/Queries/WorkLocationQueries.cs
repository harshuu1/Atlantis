using DTOs.WorkLocation;
using Entities.Models.WorkLocation;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.WorkLocation.Queries
{
     public sealed record GetAllWorkLocationsQuery() : IRequest<IEnumerable<WorkLocationModel>>;
     public sealed record GetWorkLocationByIdQuery(Int32 Id) : IRequest<WorkLocationModel?>;
     public sealed record GetWorkLocationQuery(Request Request) : IRequest<Response>;
     public sealed record GetWorkLocationListProfileQuery(Request Request) : IRequest<Response>;
}
