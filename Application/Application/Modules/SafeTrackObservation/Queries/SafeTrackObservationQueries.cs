using DTOs.SafeTrackObservation;
using Entities.Models.SafeTrackObservation;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.SafeTrackObservation.Queries
{
     public sealed record GetAllSafeTrackObservationsQuery() : IRequest<IEnumerable<SafeTrackObservationModel>>;
     public sealed record GetSafeTrackObservationByIdQuery(Int32 Id) : IRequest<SafeTrackObservationModel?>;
     public sealed record GetSafeTrackObservationQuery(Request Request) : IRequest<Response>;
     public sealed record GetSafeTrackObservationListProfileQuery(Request Request) : IRequest<Response>;
}
