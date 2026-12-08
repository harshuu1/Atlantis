using DTOs.ObservationCategory;
using Entities.Models.ObservationCategory;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ObservationCategory.Queries
{
     public sealed record GetAllObservationCategorysQuery() : IRequest<IEnumerable<ObservationCategoryModel>>;
     public sealed record GetObservationCategoryByIdQuery(Int32 Id) : IRequest<ObservationCategoryModel?>;
     public sealed record GetObservationCategoryQuery(Request Request) : IRequest<Response>;
     public sealed record GetObservationCategoryListProfileQuery(Request Request) : IRequest<Response>;
}
