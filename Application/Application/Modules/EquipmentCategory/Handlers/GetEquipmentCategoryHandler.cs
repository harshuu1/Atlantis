using MediatR;
using Interfaces;
using Application.Modules.EquipmentCategory.Queries;
using Entities.Models.Response;

namespace Application.Modules.EquipmentCategory.Handlers
{
    public class GetEquipmentCategoryHandler(IEquipmentCategory context) : IRequestHandler<GetEquipmentCategoryQuery, Response>
    {
        private readonly IEquipmentCategory _context = context;

        public async Task<Response> Handle(GetEquipmentCategoryQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetEquipmentCategory(request.Request);
            return result;
        }
    }
}
