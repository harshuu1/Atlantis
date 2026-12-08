using DTOs.HseSafetyAlert;
using Entities.Models.HseSafetyAlert;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.HseSafetyAlert.Queries
{
     public sealed record GetAllHseSafetyAlertsQuery() : IRequest<IEnumerable<HseSafetyAlertModel>>;
     public sealed record GetHseSafetyAlertByIdQuery(Int32 Id) : IRequest<HseSafetyAlertModel?>;
     public sealed record GetHseSafetyAlertQuery(Request Request) : IRequest<Response>;
     public sealed record GetHseSafetyAlertListProfileQuery(Request Request) : IRequest<Response>;
}
