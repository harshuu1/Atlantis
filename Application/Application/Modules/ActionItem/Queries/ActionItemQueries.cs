using DTOs.ActionItem;
using Entities.Models.ActionItem;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ActionItem.Queries
{
     public sealed record GetAllActionItemsQuery() : IRequest<IEnumerable<ActionItemModel>>;
     public sealed record GetActionItemByIdQuery(Int32 Id) : IRequest<ActionItemModel?>;
     public sealed record GetActionItemQuery(Request Request) : IRequest<Response>;
     public sealed record GetActionItemListProfileQuery(Request Request) : IRequest<Response>;
}
