using DTOs.PermitPrecaution;
using Entities.Models.PermitPrecaution;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PermitPrecaution.Queries
{
     public sealed record GetAllPermitPrecautionsQuery() : IRequest<IEnumerable<PermitPrecautionModel>>;
     public sealed record GetPermitPrecautionByIdQuery(Int32 Id) : IRequest<PermitPrecautionModel?>;
     public sealed record GetPermitPrecautionQuery(Request Request) : IRequest<Response>;
     public sealed record GetPermitPrecautionListProfileQuery(Request Request) : IRequest<Response>;
}
