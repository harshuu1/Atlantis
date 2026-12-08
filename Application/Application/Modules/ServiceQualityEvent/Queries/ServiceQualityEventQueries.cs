using DTOs.ServiceQualityEvent;
using Entities.Models.ServiceQualityEvent;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ServiceQualityEvent.Queries
{
     public sealed record GetAllServiceQualityEventsQuery() : IRequest<IEnumerable<ServiceQualityEventModel>>;
     public sealed record GetServiceQualityEventByIdQuery(Int32 Id) : IRequest<ServiceQualityEventModel?>;
     public sealed record GetServiceQualityEventQuery(Request Request) : IRequest<Response>;
     public sealed record GetServiceQualityEventListProfileQuery(Request Request) : IRequest<Response>;
}
