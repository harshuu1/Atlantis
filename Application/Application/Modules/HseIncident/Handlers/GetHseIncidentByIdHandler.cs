using MediatR;
using Interfaces;
using DTOs.HseIncident;
using Application.Modules.HseIncident.Queries;
using Entities.Models.HseIncident;

namespace Application.Modules.HseIncident.Handlers
{
    public class GetHseIncidentByIdHandler(IHseIncident context, IFieldPermission fieldPermission) : IRequestHandler<GetHseIncidentByIdQuery, HseIncidentModel?>
    {
        private readonly IHseIncident _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<HseIncidentModel?> Handle(GetHseIncidentByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetHseIncidentById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "HseIncident");
            return item;
        }
    }
}
