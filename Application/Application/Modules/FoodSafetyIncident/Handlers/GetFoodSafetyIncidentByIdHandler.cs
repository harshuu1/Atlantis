using MediatR;
using Interfaces;
using DTOs.FoodSafetyIncident;
using Application.Modules.FoodSafetyIncident.Queries;
using Entities.Models.FoodSafetyIncident;

namespace Application.Modules.FoodSafetyIncident.Handlers
{
    public class GetFoodSafetyIncidentByIdHandler(IFoodSafetyIncident context, IFieldPermission fieldPermission) : IRequestHandler<GetFoodSafetyIncidentByIdQuery, FoodSafetyIncidentModel?>
    {
        private readonly IFoodSafetyIncident _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<FoodSafetyIncidentModel?> Handle(GetFoodSafetyIncidentByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetFoodSafetyIncidentById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "FoodSafetyIncident");
            return item;
        }
    }
}
