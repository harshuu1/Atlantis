using Entities.Models.RootCauseFactor;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.RootCauseFactor.CardView;

namespace Application.Modules.RootCauseFactor.Commands
{
     public sealed record CreateRootCauseFactorCommand(RootCauseFactorModel RootCauseFactor) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateRootCauseFactorCommand(RootCauseFactorModel RootCauseFactor) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteRootCauseFactorCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateRootCauseFactorFormCommand(RootCauseFactorCardViewProfileDTO rootcausefactor) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateRootCauseFactorFormCommand(RootCauseFactorCardViewProfileDTO rootcausefactor) : IRequest<CreationResponseModel<Int32>>;
}
