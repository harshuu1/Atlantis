using MediatR;
using Interfaces;
using DTOs.RiskMatrixBand;
using Application.Modules.RiskMatrixBand.Queries;
using Entities.Models.RiskMatrixBand;

namespace Application.Modules.RiskMatrixBand.Handlers
{
    public class GetRiskMatrixBandByIdHandler(IRiskMatrixBand context, IFieldPermission fieldPermission) : IRequestHandler<GetRiskMatrixBandByIdQuery, RiskMatrixBandModel?>
    {
        private readonly IRiskMatrixBand _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<RiskMatrixBandModel?> Handle(GetRiskMatrixBandByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetRiskMatrixBandById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "RiskMatrixBand");
            return item;
        }
    }
}
