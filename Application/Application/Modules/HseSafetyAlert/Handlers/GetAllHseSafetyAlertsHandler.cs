using MediatR;
using Interfaces;
using Entities.Models.HseSafetyAlert;
using Application.Modules.HseSafetyAlert.Queries;

namespace Application.Modules.HseSafetyAlert.Handlers
{
    public class GetAllHseSafetyAlertsHandler(IHseSafetyAlert context, IFieldPermission fieldPermission) : IRequestHandler<GetAllHseSafetyAlertsQuery, IEnumerable<HseSafetyAlertModel>>
    {
        private readonly IHseSafetyAlert _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<HseSafetyAlertModel>> Handle(GetAllHseSafetyAlertsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllHseSafetyAlert()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "HseSafetyAlert");
            return items;
        }
    }
}
