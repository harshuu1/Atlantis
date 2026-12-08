using DTOs.CrewShift;
using Entities.Models.CrewShift;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.CrewShift.Queries
{
     public sealed record GetAllCrewShiftsQuery() : IRequest<IEnumerable<CrewShiftModel>>;
     public sealed record GetCrewShiftByIdQuery(Int32 Id) : IRequest<CrewShiftModel?>;
     public sealed record GetCrewShiftQuery(Request Request) : IRequest<Response>;
     public sealed record GetCrewShiftListProfileQuery(Request Request) : IRequest<Response>;
}
