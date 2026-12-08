using Entities.Models.ContractorFirm;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.ContractorFirm.CardView;

namespace Application.Modules.ContractorFirm.Commands
{
     public sealed record CreateContractorFirmCommand(ContractorFirmModel ContractorFirm) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateContractorFirmCommand(ContractorFirmModel ContractorFirm) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteContractorFirmCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateContractorFirmFormCommand(ContractorFirmCardViewProfileDTO contractorfirm) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateContractorFirmFormCommand(ContractorFirmCardViewProfileDTO contractorfirm) : IRequest<CreationResponseModel<Int32>>;
}
