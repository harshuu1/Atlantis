using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.JourneyVehicle;
using DTOs.JourneyVehicle;

namespace Interfaces
    {
    public interface IJourneyVehicle
    {
        Task<Response>GetJourneyVehicle(Request request);
        Task<List<JourneyVehicleModel>> GetAllJourneyVehicle();
        Task<JourneyVehicleModel?> GetJourneyVehicleById(Int32 id);
        Task<Response> GetJourneyVehicle_JourneyVehicleListProfile(Request request);
        Task<IEnumerable<JourneyVehicleReferenceResponse>> GetJourneyVehicleReferencesAsync(Int32 journeyvehicleId);
        Task<CreationResponseModel<Int32>>CreateJourneyVehicle(JourneyVehicleModel journeyvehicle);
        Task<CreationResponseModel<Int32>>UpdateJourneyVehicle(JourneyVehicleModel journeyvehicle);
        Task<bool>DeleteJourneyVehicle(Int32 id);
        Task<CreationResponseModel<Int32>>CreateJourneyVehicleForm(JourneyVehicleModel journeyvehicle);
        Task<CreationResponseModel<Int32>>UpdateJourneyVehicleForm(JourneyVehicleModel journeyvehicle);
    }
}
