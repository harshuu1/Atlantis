using DTOs.HseIncident;
using Entities.Models.HseIncident;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.HseIncident.Queries
{
     public sealed record GetAllHseIncidentsQuery() : IRequest<IEnumerable<HseIncidentModel>>;
     public sealed record GetHseIncidentByIdQuery(Int32 Id) : IRequest<HseIncidentModel?>;
     public sealed record GetHseIncidentQuery(Request Request) : IRequest<Response>;
     public sealed record GetHseIncidentListProfileQuery(Request Request) : IRequest<Response>;
}
