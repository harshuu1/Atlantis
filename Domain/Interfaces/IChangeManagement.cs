using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ChangeManagement;
using DTOs.ChangeManagement;

namespace Interfaces
    {
    public interface IChangeManagement
    {
        Task<Response>GetChangeManagement(Request request);
        Task<List<ChangeManagementModel>> GetAllChangeManagement();
        Task<ChangeManagementModel?> GetChangeManagementById(Int32 id);
        Task<Response> GetChangeManagement_ChangeManagementListProfile(Request request);
        Task<IEnumerable<ChangeManagementReferenceResponse>> GetChangeManagementReferencesAsync(Int32 changemanagementId);
        Task<CreationResponseModel<Int32>>CreateChangeManagement(ChangeManagementModel changemanagement);
        Task<CreationResponseModel<Int32>>UpdateChangeManagement(ChangeManagementModel changemanagement);
        Task<bool>DeleteChangeManagement(Int32 id);

        // Worklocation Mapping Methods
        Task DeleteChangeManagement_AffectedAreasMappingsByChangeManagementId(Int32 changemanagementId);
        Task SaveChangeManagement_AffectedAreasMappings(List<ChangeManagement_AffectedAreasModel> mappings);

        Task<CreationResponseModel<Int32>>CreateChangeManagementForm(ChangeManagementModel changemanagement);
        Task<CreationResponseModel<Int32>>UpdateChangeManagementForm(ChangeManagementModel changemanagement);
    }
}
