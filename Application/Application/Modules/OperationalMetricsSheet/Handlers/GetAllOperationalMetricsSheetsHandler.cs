using MediatR;
using Interfaces;
using Entities.Models.OperationalMetricsSheet;
using Application.Modules.OperationalMetricsSheet.Queries;

namespace Application.Modules.OperationalMetricsSheet.Handlers
{
    public class GetAllOperationalMetricsSheetsHandler(IOperationalMetricsSheet context, IFieldPermission fieldPermission) : IRequestHandler<GetAllOperationalMetricsSheetsQuery, IEnumerable<OperationalMetricsSheetModel>>
    {
        private readonly IOperationalMetricsSheet _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<OperationalMetricsSheetModel>> Handle(GetAllOperationalMetricsSheetsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllOperationalMetricsSheet()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "OperationalMetricsSheet");
            return items;
        }
    }
}
