using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.PermitToWork;
using DTOs.PermitToWork;

namespace Interfaces
    {
    public interface IPermitToWork
    {
        Task<Response>GetPermitToWork(Request request);
        Task<List<PermitToWorkModel>> GetAllPermitToWork();
        Task<PermitToWorkModel?> GetPermitToWorkById(Int32 id);
        Task<Response> GetPermitToWork_PermitToWorkListProfile(Request request);
        Task<IEnumerable<PermitToWorkReferenceResponse>> GetPermitToWorkReferencesAsync(Int32 permittoworkId);
        Task<CreationResponseModel<Int32>>CreatePermitToWork(PermitToWorkModel permittowork);
        Task<CreationResponseModel<Int32>>UpdatePermitToWork(PermitToWorkModel permittowork);
        Task<bool>DeletePermitToWork(Int32 id);

        // Permitprecaution Mapping Methods
        Task DeletePermitToWork_PrecautionsSelectedMappingsByPermitToWorkId(Int32 permittoworkId);
        Task SavePermitToWork_PrecautionsSelectedMappings(List<PermitToWork_PrecautionsSelectedModel> mappings);

        Task<CreationResponseModel<Int32>>CreatePermitToWorkForm(PermitToWorkModel permittowork);
        Task<CreationResponseModel<Int32>>UpdatePermitToWorkForm(PermitToWorkModel permittowork);
    }
}
