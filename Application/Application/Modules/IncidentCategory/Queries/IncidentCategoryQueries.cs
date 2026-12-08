using DTOs.IncidentCategory;
using Entities.Models.IncidentCategory;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.IncidentCategory.Queries
{
     public sealed record GetAllIncidentCategorysQuery() : IRequest<IEnumerable<IncidentCategoryModel>>;
     public sealed record GetIncidentCategoryByIdQuery(Int32 Id) : IRequest<IncidentCategoryModel?>;
     public sealed record GetIncidentCategoryQuery(Request Request) : IRequest<Response>;
     public sealed record GetIncidentCategoryListProfileQuery(Request Request) : IRequest<Response>;
}
