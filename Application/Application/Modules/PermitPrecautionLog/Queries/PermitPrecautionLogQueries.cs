using DTOs.PermitPrecautionLog;
using Entities.Models.PermitPrecautionLog;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PermitPrecautionLog.Queries
{
     public sealed record GetAllPermitPrecautionLogsQuery() : IRequest<IEnumerable<PermitPrecautionLogModel>>;
     public sealed record GetPermitPrecautionLogByIdQuery(Int32 Id) : IRequest<PermitPrecautionLogModel?>;
     public sealed record GetPermitPrecautionLogQuery(Request Request) : IRequest<Response>;
     public sealed record GetPermitPrecautionLogListProfileQuery(Request Request) : IRequest<Response>;
}
