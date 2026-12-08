using MediatR;
using Interfaces;
using Application.Modules.EquipmentCategory.Queries;
using Entities.Models.Response;

namespace Application.Modules.EquipmentCategory.Handlers
{
    public class GetEquipmentCategoryListProfileHandler(IEquipmentCategory context) : IRequestHandler<GetEquipmentCategoryListProfileQuery, Response>
    {
        private readonly IEquipmentCategory _context = context;

        public async Task<Response> Handle(GetEquipmentCategoryListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetEquipmentCategory_EquipmentCategoryListProfile(request.Request);
            return result;
        }
    }
}
