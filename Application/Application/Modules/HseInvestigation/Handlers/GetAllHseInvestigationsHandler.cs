using MediatR;
using Interfaces;
using Entities.Models.HseInvestigation;
using Application.Modules.HseInvestigation.Queries;

namespace Application.Modules.HseInvestigation.Handlers
{
    public class GetAllHseInvestigationsHandler(IHseInvestigation context, IFieldPermission fieldPermission) : IRequestHandler<GetAllHseInvestigationsQuery, IEnumerable<HseInvestigationModel>>
    {
        private readonly IHseInvestigation _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<HseInvestigationModel>> Handle(GetAllHseInvestigationsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllHseInvestigation()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "HseInvestigation");
            return items;
        }
    }
}
