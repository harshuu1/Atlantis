using Entities.Models.EquipmentRegistry;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.EquipmentRegistryFormDocument;

namespace Interfaces
{
    public interface IEquipmentRegistryFormDocument
    {
        Task<int> Create(EquipmentRegistryFormDocumentModel document);
        Task<bool> Update(EquipmentRegistryFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<EquipmentRegistryFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
