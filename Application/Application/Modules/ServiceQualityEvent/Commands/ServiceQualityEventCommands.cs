using Entities.Models.ServiceQualityEvent;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ServiceQualityEvent.CardView;

namespace Application.Modules.ServiceQualityEvent.Commands
{
     public sealed record CreateServiceQualityEventCommand(ServiceQualityEventModel ServiceQualityEvent) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateServiceQualityEventCommand(ServiceQualityEventModel ServiceQualityEvent) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteServiceQualityEventCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateServiceQualityEventFormCommand(ServiceQualityEventCardViewProfileDTO servicequalityevent) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateServiceQualityEventFormCommand(ServiceQualityEventCardViewProfileDTO servicequalityevent) : IRequest<CreationResponseModel<Int32>>;
}
