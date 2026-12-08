using DTOs.ContractorFirm;
using Entities.Models.ContractorFirm;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ContractorFirm.Queries
{
     public sealed record GetAllContractorFirmsQuery() : IRequest<IEnumerable<ContractorFirmModel>>;
     public sealed record GetContractorFirmByIdQuery(Int32 Id) : IRequest<ContractorFirmModel?>;
     public sealed record GetContractorFirmQuery(Request Request) : IRequest<Response>;
     public sealed record GetContractorFirmListProfileQuery(Request Request) : IRequest<Response>;
}
