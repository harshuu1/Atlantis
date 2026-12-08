using Entities.Models.NonConformance;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.NonConformance.CardView;

namespace Application.Modules.NonConformance.Commands
{
     public sealed record CreateNonConformanceCommand(NonConformanceModel NonConformance) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateNonConformanceCommand(NonConformanceModel NonConformance) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteNonConformanceCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateNonConformanceFormCommand(NonConformanceCardViewProfileDTO nonconformance) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateNonConformanceFormCommand(NonConformanceCardViewProfileDTO nonconformance) : IRequest<CreationResponseModel<Int32>>;
}
