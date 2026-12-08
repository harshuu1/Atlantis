using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.EquipmentRegistry;
using DTOs.EquipmentRegistry;

namespace Interfaces
    {
    public interface IEquipmentRegistry
    {
        Task<Response>GetEquipmentRegistry(Request request);
        Task<List<EquipmentRegistryModel>> GetAllEquipmentRegistry();
        Task<EquipmentRegistryModel?> GetEquipmentRegistryById(Int32 id);
        Task<Response> GetEquipmentRegistry_EquipmentRegistryListProfile(Request request);
        Task<IEnumerable<EquipmentRegistryReferenceResponse>> GetEquipmentRegistryReferencesAsync(Int32 equipmentregistryId);
        Task<CreationResponseModel<Int32>>CreateEquipmentRegistry(EquipmentRegistryModel equipmentregistry);
        Task<CreationResponseModel<Int32>>UpdateEquipmentRegistry(EquipmentRegistryModel equipmentregistry);
        Task<bool>DeleteEquipmentRegistry(Int32 id);
        Task<CreationResponseModel<Int32>>CreateEquipmentRegistryForm(EquipmentRegistryModel equipmentregistry);
        Task<CreationResponseModel<Int32>>UpdateEquipmentRegistryForm(EquipmentRegistryModel equipmentregistry);
    }
}
