using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.HseIncident;
using DTOs.HseIncident;

namespace Interfaces
    {
    public interface IHseIncident
    {
        Task<Response>GetHseIncident(Request request);
        Task<List<HseIncidentModel>> GetAllHseIncident();
        Task<HseIncidentModel?> GetHseIncidentById(Int32 id);
        Task<Response> GetHseIncident_HseIncidentListProfile(Request request);
        Task<IEnumerable<HseIncidentReferenceResponse>> GetHseIncidentReferencesAsync(Int32 hseincidentId);
        Task<CreationResponseModel<Int32>>CreateHseIncident(HseIncidentModel hseincident);
        Task<CreationResponseModel<Int32>>UpdateHseIncident(HseIncidentModel hseincident);
        Task<bool>DeleteHseIncident(Int32 id);
        Task<CreationResponseModel<Int32>>CreateHseIncidentForm(HseIncidentModel hseincident);
        Task<CreationResponseModel<Int32>>UpdateHseIncidentForm(HseIncidentModel hseincident);
    }
}
