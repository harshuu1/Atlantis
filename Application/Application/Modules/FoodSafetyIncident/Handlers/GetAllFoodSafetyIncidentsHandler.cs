using MediatR;
using Interfaces;
using Entities.Models.FoodSafetyIncident;
using Application.Modules.FoodSafetyIncident.Queries;

namespace Application.Modules.FoodSafetyIncident.Handlers
{
    public class GetAllFoodSafetyIncidentsHandler(IFoodSafetyIncident context, IFieldPermission fieldPermission) : IRequestHandler<GetAllFoodSafetyIncidentsQuery, IEnumerable<FoodSafetyIncidentModel>>
    {
        private readonly IFoodSafetyIncident _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<FoodSafetyIncidentModel>> Handle(GetAllFoodSafetyIncidentsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllFoodSafetyIncident()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "FoodSafetyIncident");
            return items;
        }
    }
}
