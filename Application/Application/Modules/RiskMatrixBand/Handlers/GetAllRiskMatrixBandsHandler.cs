using MediatR;
using Interfaces;
using Entities.Models.RiskMatrixBand;
using Application.Modules.RiskMatrixBand.Queries;

namespace Application.Modules.RiskMatrixBand.Handlers
{
    public class GetAllRiskMatrixBandsHandler(IRiskMatrixBand context, IFieldPermission fieldPermission) : IRequestHandler<GetAllRiskMatrixBandsQuery, IEnumerable<RiskMatrixBandModel>>
    {
        private readonly IRiskMatrixBand _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<RiskMatrixBandModel>> Handle(GetAllRiskMatrixBandsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllRiskMatrixBand()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "RiskMatrixBand");
            return items;
        }
    }
}
