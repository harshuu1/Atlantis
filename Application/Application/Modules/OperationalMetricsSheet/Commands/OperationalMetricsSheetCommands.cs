using Entities.Models.OperationalMetricsSheet;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.OperationalMetricsSheet.CardView;

namespace Application.Modules.OperationalMetricsSheet.Commands
{
     public sealed record CreateOperationalMetricsSheetCommand(OperationalMetricsSheetModel OperationalMetricsSheet) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateOperationalMetricsSheetCommand(OperationalMetricsSheetModel OperationalMetricsSheet) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteOperationalMetricsSheetCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateOperationalMetricsSheetFormCommand(OperationalMetricsSheetCardViewProfileDTO operationalmetricssheet) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateOperationalMetricsSheetFormCommand(OperationalMetricsSheetCardViewProfileDTO operationalmetricssheet) : IRequest<CreationResponseModel<Int32>>;
}
