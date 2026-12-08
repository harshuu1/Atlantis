using MediatR;
using Interfaces;
using Application.Modules.EquipmentRegistry.Queries;
using Entities.Models.Response;

namespace Application.Modules.EquipmentRegistry.Handlers
{
    public class GetEquipmentRegistryHandler(IEquipmentRegistry context) : IRequestHandler<GetEquipmentRegistryQuery, Response>
    {
        private readonly IEquipmentRegistry _context = context;

        public async Task<Response> Handle(GetEquipmentRegistryQuery request, CancellationToken cancellationToken)
        {
            var result = await _context.GetEquipmentRegistry(request.Request);
            return result;
        }
    }
}
