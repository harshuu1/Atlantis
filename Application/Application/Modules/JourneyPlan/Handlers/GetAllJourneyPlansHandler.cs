using MediatR;
using Interfaces;
using Entities.Models.JourneyPlan;
using Application.Modules.JourneyPlan.Queries;

namespace Application.Modules.JourneyPlan.Handlers
{
    public class GetAllJourneyPlansHandler(IJourneyPlan context, IFieldPermission fieldPermission) : IRequestHandler<GetAllJourneyPlansQuery, IEnumerable<JourneyPlanModel>>
    {
        private readonly IJourneyPlan _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<JourneyPlanModel>> Handle(GetAllJourneyPlansQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllJourneyPlan()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "JourneyPlan");
            return items;
        }
    }
}
