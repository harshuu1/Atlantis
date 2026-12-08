using Entities.Models.JourneyPlan;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.JourneyPlan.CardView;

namespace Application.Modules.JourneyPlan.Commands
{
     public sealed record CreateJourneyPlanCommand(JourneyPlanModel JourneyPlan) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateJourneyPlanCommand(JourneyPlanModel JourneyPlan) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteJourneyPlanCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateJourneyPlanFormCommand(JourneyPlanCardViewProfileDTO journeyplan) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateJourneyPlanFormCommand(JourneyPlanCardViewProfileDTO journeyplan) : IRequest<CreationResponseModel<Int32>>;
}
