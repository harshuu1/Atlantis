using Entities.Models.BusinessUnit;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.BusinessUnit.CardView;

namespace Application.Modules.BusinessUnit.Commands
{
     public sealed record CreateBusinessUnitCommand(BusinessUnitModel BusinessUnit) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateBusinessUnitCommand(BusinessUnitModel BusinessUnit) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteBusinessUnitCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateBusinessUnitFormCommand(BusinessUnitCardViewProfileDTO businessunit) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateBusinessUnitFormCommand(BusinessUnitCardViewProfileDTO businessunit) : IRequest<CreationResponseModel<Int32>>;
}
