using MediatR;
using Interfaces;
using DTOs.JourneyVehicle;
using Application.Modules.JourneyVehicle.Queries;
using Entities.Models.JourneyVehicle;

namespace Application.Modules.JourneyVehicle.Handlers
{
    public class GetJourneyVehicleByIdHandler(IJourneyVehicle context, IFieldPermission fieldPermission) : IRequestHandler<GetJourneyVehicleByIdQuery, JourneyVehicleModel?>
    {
        private readonly IJourneyVehicle _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<JourneyVehicleModel?> Handle(GetJourneyVehicleByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetJourneyVehicleById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "JourneyVehicle");
            return item;
        }
    }
}
