using DTOs.HseLossDetail;
using Entities.Models.HseLossDetail;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.HseLossDetail.Queries
{
     public sealed record GetAllHseLossDetailsQuery() : IRequest<IEnumerable<HseLossDetailModel>>;
     public sealed record GetHseLossDetailByIdQuery(Int32 Id) : IRequest<HseLossDetailModel?>;
     public sealed record GetHseLossDetailQuery(Request Request) : IRequest<Response>;
     public sealed record GetHseLossDetailListProfileQuery(Request Request) : IRequest<Response>;
}
