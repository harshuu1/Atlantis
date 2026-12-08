using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.JourneyPlan;
using DTOs.JourneyPlan;

namespace Interfaces
    {
    public interface IJourneyPlan
    {
        Task<Response>GetJourneyPlan(Request request);
        Task<List<JourneyPlanModel>> GetAllJourneyPlan();
        Task<JourneyPlanModel?> GetJourneyPlanById(Int32 id);
        Task<Response> GetJourneyPlan_JourneyPlanListProfile(Request request);
        Task<IEnumerable<JourneyPlanReferenceResponse>> GetJourneyPlanReferencesAsync(Int32 journeyplanId);
        Task<CreationResponseModel<Int32>>CreateJourneyPlan(JourneyPlanModel journeyplan);
        Task<CreationResponseModel<Int32>>UpdateJourneyPlan(JourneyPlanModel journeyplan);
        Task<bool>DeleteJourneyPlan(Int32 id);
        Task<CreationResponseModel<Int32>>CreateJourneyPlanForm(JourneyPlanModel journeyplan);
        Task<CreationResponseModel<Int32>>UpdateJourneyPlanForm(JourneyPlanModel journeyplan);
    }
}
