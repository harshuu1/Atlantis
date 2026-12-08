using DTOs.EquipmentCategory;
using Entities.Models.EquipmentCategory;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.EquipmentCategory.Queries
{
     public sealed record GetAllEquipmentCategorysQuery() : IRequest<IEnumerable<EquipmentCategoryModel>>;
     public sealed record GetEquipmentCategoryByIdQuery(Int32 Id) : IRequest<EquipmentCategoryModel?>;
     public sealed record GetEquipmentCategoryQuery(Request Request) : IRequest<Response>;
     public sealed record GetEquipmentCategoryListProfileQuery(Request Request) : IRequest<Response>;
}
