using DTOs.EquipmentRegistry;
using Entities.Models.EquipmentRegistry;
using Entities.Models.Request;
using Entities.Models.Response;
using MediatR;

namespace Application.Modules.EquipmentRegistry.Queries
{
     public sealed record GetAllEquipmentRegistrysQuery() : IRequest<IEnumerable<EquipmentRegistryModel>>;
     public sealed record GetEquipmentRegistryByIdQuery(Int32 Id) : IRequest<EquipmentRegistryModel?>;
     public sealed record GetEquipmentRegistryQuery(Request Request) : IRequest<Response>;
     public sealed record GetEquipmentRegistryListProfileQuery(Request Request) : IRequest<Response>;
}
