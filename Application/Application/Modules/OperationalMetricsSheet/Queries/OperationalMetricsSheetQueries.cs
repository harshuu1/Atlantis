using DTOs.OperationalMetricsSheet;
using Entities.Models.OperationalMetricsSheet;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.OperationalMetricsSheet.Queries
{
     public sealed record GetAllOperationalMetricsSheetsQuery() : IRequest<IEnumerable<OperationalMetricsSheetModel>>;
     public sealed record GetOperationalMetricsSheetByIdQuery(Int32 Id) : IRequest<OperationalMetricsSheetModel?>;
     public sealed record GetOperationalMetricsSheetQuery(Request Request) : IRequest<Response>;
     public sealed record GetOperationalMetricsSheetListProfileQuery(Request Request) : IRequest<Response>;
}
