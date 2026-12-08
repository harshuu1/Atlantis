using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.HseSafetyAlert;
using DTOs.HseSafetyAlert;

namespace Interfaces
    {
    public interface IHseSafetyAlert
    {
        Task<Response>GetHseSafetyAlert(Request request);
        Task<List<HseSafetyAlertModel>> GetAllHseSafetyAlert();
        Task<HseSafetyAlertModel?> GetHseSafetyAlertById(Int32 id);
        Task<Response> GetHseSafetyAlert_HseSafetyAlertListProfile(Request request);
        Task<IEnumerable<HseSafetyAlertReferenceResponse>> GetHseSafetyAlertReferencesAsync(Int32 hsesafetyalertId);
        Task<CreationResponseModel<Int32>>CreateHseSafetyAlert(HseSafetyAlertModel hsesafetyalert);
        Task<CreationResponseModel<Int32>>UpdateHseSafetyAlert(HseSafetyAlertModel hsesafetyalert);
        Task<bool>DeleteHseSafetyAlert(Int32 id);

        // Businessunit Mapping Methods
        Task DeleteHseSafetyAlert_TargetBusinessUnitsMappingsByHseSafetyAlertId(Int32 hsesafetyalertId);
        Task SaveHseSafetyAlert_TargetBusinessUnitsMappings(List<HseSafetyAlert_TargetBusinessUnitsModel> mappings);

        Task<CreationResponseModel<Int32>>CreateHseSafetyAlertForm(HseSafetyAlertModel hsesafetyalert);
        Task<CreationResponseModel<Int32>>UpdateHseSafetyAlertForm(HseSafetyAlertModel hsesafetyalert);
    }
}
