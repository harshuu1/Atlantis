using MediatR;
using Interfaces;
using DTOs.JourneyPlan;
using Application.Modules.JourneyPlan.Queries;
using Entities.Models.JourneyPlan;

namespace Application.Modules.JourneyPlan.Handlers
{
    public class GetJourneyPlanByIdHandler(IJourneyPlan context, IFieldPermission fieldPermission) : IRequestHandler<GetJourneyPlanByIdQuery, JourneyPlanModel?>
    {
        private readonly IJourneyPlan _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<JourneyPlanModel?> Handle(GetJourneyPlanByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetJourneyPlanById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "JourneyPlan");
            return item;
        }
    }
}
