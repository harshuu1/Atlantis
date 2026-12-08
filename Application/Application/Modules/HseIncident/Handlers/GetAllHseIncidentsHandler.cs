using MediatR;
using Interfaces;
using Entities.Models.HseIncident;
using Application.Modules.HseIncident.Queries;

namespace Application.Modules.HseIncident.Handlers
{
    public class GetAllHseIncidentsHandler(IHseIncident context, IFieldPermission fieldPermission) : IRequestHandler<GetAllHseIncidentsQuery, IEnumerable<HseIncidentModel>>
    {
        private readonly IHseIncident _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<HseIncidentModel>> Handle(GetAllHseIncidentsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllHseIncident()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "HseIncident");
            return items;
        }
    }
}
