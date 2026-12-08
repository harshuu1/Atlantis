using Entities.Models.EquipmentRegistry;
using Entities.Models.CreationResponse;
using MediatR;
using DTOs.EquipmentRegistry.CardView;

namespace Application.Modules.EquipmentRegistry.Commands
{
     public sealed record CreateEquipmentRegistryCommand(EquipmentRegistryModel EquipmentRegistry) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateEquipmentRegistryCommand(EquipmentRegistryModel EquipmentRegistry) : IRequest<CreationResponseModel<Int32>>;
     public sealed record DeleteEquipmentRegistryCommand(Int32 Id) : IRequest<bool>;
     public sealed record CreateEquipmentRegistryFormCommand(EquipmentRegistryCardViewProfileDTO equipmentregistry) : IRequest<CreationResponseModel<Int32>>;
     public sealed record UpdateEquipmentRegistryFormCommand(EquipmentRegistryCardViewProfileDTO equipmentregistry) : IRequest<CreationResponseModel<Int32>>;
}
