using MediatR;
using Interfaces;
using Entities.Models.ContractorFirm;
using Application.Modules.ContractorFirm.Queries;

namespace Application.Modules.ContractorFirm.Handlers
{
    public class GetAllContractorFirmsHandler(IContractorFirm context, IFieldPermission fieldPermission) : IRequestHandler<GetAllContractorFirmsQuery, IEnumerable<ContractorFirmModel>>
    {
        private readonly IContractorFirm _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<ContractorFirmModel>> Handle(GetAllContractorFirmsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllContractorFirm()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "ContractorFirm");
            return items;
        }
    }
}
