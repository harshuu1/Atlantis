using DTOs.HazardControlItem;
using Entities.Models.HazardControlItem;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.HazardControlItem.Queries
{
     public sealed record GetAllHazardControlItemsQuery() : IRequest<IEnumerable<HazardControlItemModel>>;
     public sealed record GetHazardControlItemByIdQuery(Int32 Id) : IRequest<HazardControlItemModel?>;
     public sealed record GetHazardControlItemQuery(Request Request) : IRequest<Response>;
     public sealed record GetHazardControlItemListProfileQuery(Request Request) : IRequest<Response>;
}
