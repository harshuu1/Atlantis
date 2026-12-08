using MediatR;
using Interfaces;
using Entities.Models.JourneyVehicle;
using Application.Modules.JourneyVehicle.Queries;

namespace Application.Modules.JourneyVehicle.Handlers
{
    public class GetAllJourneyVehiclesHandler(IJourneyVehicle context, IFieldPermission fieldPermission) : IRequestHandler<GetAllJourneyVehiclesQuery, IEnumerable<JourneyVehicleModel>>
    {
        private readonly IJourneyVehicle _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<JourneyVehicleModel>> Handle(GetAllJourneyVehiclesQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllJourneyVehicle()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "JourneyVehicle");
            return items;
        }
    }
}
