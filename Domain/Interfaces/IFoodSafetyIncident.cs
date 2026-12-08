using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.FoodSafetyIncident;
using DTOs.FoodSafetyIncident;

namespace Interfaces
    {
    public interface IFoodSafetyIncident
    {
        Task<Response>GetFoodSafetyIncident(Request request);
        Task<List<FoodSafetyIncidentModel>> GetAllFoodSafetyIncident();
        Task<FoodSafetyIncidentModel?> GetFoodSafetyIncidentById(Int32 id);
        Task<Response> GetFoodSafetyIncident_FoodSafetyIncidentListProfile(Request request);
        Task<IEnumerable<FoodSafetyIncidentReferenceResponse>> GetFoodSafetyIncidentReferencesAsync(Int32 foodsafetyincidentId);
        Task<CreationResponseModel<Int32>>CreateFoodSafetyIncident(FoodSafetyIncidentModel foodsafetyincident);
        Task<CreationResponseModel<Int32>>UpdateFoodSafetyIncident(FoodSafetyIncidentModel foodsafetyincident);
        Task<bool>DeleteFoodSafetyIncident(Int32 id);
        Task<CreationResponseModel<Int32>>CreateFoodSafetyIncidentForm(FoodSafetyIncidentModel foodsafetyincident);
        Task<CreationResponseModel<Int32>>UpdateFoodSafetyIncidentForm(FoodSafetyIncidentModel foodsafetyincident);
    }
}
