using DTOs.ActionPriority;
using Entities.Models.ActionPriority;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.ActionPriority.Queries
{
     public sealed record GetAllActionPrioritysQuery() : IRequest<IEnumerable<ActionPriorityModel>>;
     public sealed record GetActionPriorityByIdQuery(Int32 Id) : IRequest<ActionPriorityModel?>;
     public sealed record GetActionPriorityQuery(Request Request) : IRequest<Response>;
     public sealed record GetActionPriorityListProfileQuery(Request Request) : IRequest<Response>;
}
