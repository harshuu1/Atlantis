using MediatR;
using Interfaces;
using Application.Modules.EquipmentRegistry.Queries;
using Entities.Models.Response;

namespace Application.Modules.EquipmentRegistry.Handlers
{
    public class GetEquipmentRegistryListProfileHandler(IEquipmentRegistry context) : IRequestHandler<GetEquipmentRegistryListProfileQuery, Response>
    {
        private readonly IEquipmentRegistry _context = context;

        public async Task<Response> Handle(GetEquipmentRegistryListProfileQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetEquipmentRegistry_EquipmentRegistryListProfile(request.Request);
            return result;
        }
    }
}
