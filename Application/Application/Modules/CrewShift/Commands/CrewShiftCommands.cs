using Entities.Models.CrewShift;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.CrewShift.CardView;

namespace Application.Modules.CrewShift.Commands
{
     public sealed record CreateCrewShiftCommand(CrewShiftModel CrewShift) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCrewShiftCommand(CrewShiftModel CrewShift) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteCrewShiftCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateCrewShiftFormCommand(CrewShiftCardViewProfileDTO crewshift) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateCrewShiftFormCommand(CrewShiftCardViewProfileDTO crewshift) : IRequest<CreationResponseModel<Int32>>;
}
