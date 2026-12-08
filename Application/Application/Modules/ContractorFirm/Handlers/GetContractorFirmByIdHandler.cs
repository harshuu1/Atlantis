using MediatR;
using Interfaces;
using DTOs.ContractorFirm;
using Application.Modules.ContractorFirm.Queries;
using Entities.Models.ContractorFirm;

namespace Application.Modules.ContractorFirm.Handlers
{
    public class GetContractorFirmByIdHandler(IContractorFirm context, IFieldPermission fieldPermission) : IRequestHandler<GetContractorFirmByIdQuery, ContractorFirmModel?>
    {
        private readonly IContractorFirm _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<ContractorFirmModel?> Handle(GetContractorFirmByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetContractorFirmById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "ContractorFirm");
            return item;
        }
    }
}
