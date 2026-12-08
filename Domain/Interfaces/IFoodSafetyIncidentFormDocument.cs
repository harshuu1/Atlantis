using Entities.Models.FoodSafetyIncident;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.FoodSafetyIncidentFormDocument;

namespace Interfaces
{
    public interface IFoodSafetyIncidentFormDocument
    {
        Task<int> Create(FoodSafetyIncidentFormDocumentModel document);
        Task<bool> Update(FoodSafetyIncidentFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<FoodSafetyIncidentFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
