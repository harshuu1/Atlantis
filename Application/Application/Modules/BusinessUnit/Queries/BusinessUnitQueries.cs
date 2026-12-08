using DTOs.BusinessUnit;
using Entities.Models.BusinessUnit;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.BusinessUnit.Queries
{
     public sealed record GetAllBusinessUnitsQuery() : IRequest<IEnumerable<BusinessUnitModel>>;
     public sealed record GetBusinessUnitByIdQuery(Int32 Id) : IRequest<BusinessUnitModel?>;
     public sealed record GetBusinessUnitQuery(Request Request) : IRequest<Response>;
     public sealed record GetBusinessUnitListProfileQuery(Request Request) : IRequest<Response>;
}
