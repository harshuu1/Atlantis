using MediatR;
using Interfaces;
using DTOs.OperationalMetricsSheet;
using Application.Modules.OperationalMetricsSheet.Queries;
using Entities.Models.OperationalMetricsSheet;

namespace Application.Modules.OperationalMetricsSheet.Handlers
{
    public class GetOperationalMetricsSheetByIdHandler(IOperationalMetricsSheet context, IFieldPermission fieldPermission) : IRequestHandler<GetOperationalMetricsSheetByIdQuery, OperationalMetricsSheetModel?>
    {
        private readonly IOperationalMetricsSheet _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<OperationalMetricsSheetModel?> Handle(GetOperationalMetricsSheetByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetOperationalMetricsSheetById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "OperationalMetricsSheet");
            return item;
        }
    }
}
