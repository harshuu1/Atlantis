using DTOs.CompanyEntity;
using Entities.Models.CompanyEntity;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.CompanyEntity.Queries
{
     public sealed record GetAllCompanyEntitysQuery() : IRequest<IEnumerable<CompanyEntityModel>>;
     public sealed record GetCompanyEntityByIdQuery(Int32 Id) : IRequest<CompanyEntityModel?>;
     public sealed record GetCompanyEntityQuery(Request Request) : IRequest<Response>;
     public sealed record GetCompanyEntityListProfileQuery(Request Request) : IRequest<Response>;
}
