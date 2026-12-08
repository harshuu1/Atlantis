using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.HseInvestigation;
using DTOs.HseInvestigation;

namespace Interfaces
    {
    public interface IHseInvestigation
    {
        Task<Response>GetHseInvestigation(Request request);
        Task<List<HseInvestigationModel>> GetAllHseInvestigation();
        Task<HseInvestigationModel?> GetHseInvestigationById(Int32 id);
        Task<Response> GetHseInvestigation_HseInvestigationListProfile(Request request);
        Task<IEnumerable<HseInvestigationReferenceResponse>> GetHseInvestigationReferencesAsync(Int32 hseinvestigationId);
        Task<CreationResponseModel<Int32>>CreateHseInvestigation(HseInvestigationModel hseinvestigation);
        Task<CreationResponseModel<Int32>>UpdateHseInvestigation(HseInvestigationModel hseinvestigation);
        Task<bool>DeleteHseInvestigation(Int32 id);

        // Rootcausefactor Mapping Methods
        Task DeleteHseInvestigation_RootCauseFactorsMappingsByHseInvestigationId(Int32 hseinvestigationId);
        Task SaveHseInvestigation_RootCauseFactorsMappings(List<HseInvestigation_RootCauseFactorsModel> mappings);

        Task<CreationResponseModel<Int32>>CreateHseInvestigationForm(HseInvestigationModel hseinvestigation);
        Task<CreationResponseModel<Int32>>UpdateHseInvestigationForm(HseInvestigationModel hseinvestigation);
    }
}
