using DTOs.PermitTypeMaster;
using Entities.Models.PermitTypeMaster;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.PermitTypeMaster.Queries
{
     public sealed record GetAllPermitTypeMastersQuery() : IRequest<IEnumerable<PermitTypeMasterModel>>;
     public sealed record GetPermitTypeMasterByIdQuery(Int32 Id) : IRequest<PermitTypeMasterModel?>;
     public sealed record GetPermitTypeMasterQuery(Request Request) : IRequest<Response>;
     public sealed record GetPermitTypeMasterListProfileQuery(Request Request) : IRequest<Response>;
}
