using DTOs.JourneyPlan;
using Entities.Models.JourneyPlan;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.JourneyPlan.Queries
{
     public sealed record GetAllJourneyPlansQuery() : IRequest<IEnumerable<JourneyPlanModel>>;
     public sealed record GetJourneyPlanByIdQuery(Int32 Id) : IRequest<JourneyPlanModel?>;
     public sealed record GetJourneyPlanQuery(Request Request) : IRequest<Response>;
     public sealed record GetJourneyPlanListProfileQuery(Request Request) : IRequest<Response>;
}
