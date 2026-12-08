using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.PermitTypeMaster;
using DTOs.PermitTypeMaster;

namespace Interfaces
    {
    public interface IPermitTypeMaster
    {
        Task<Response>GetPermitTypeMaster(Request request);
        Task<List<PermitTypeMasterModel>> GetAllPermitTypeMaster();
        Task<PermitTypeMasterModel?> GetPermitTypeMasterById(Int32 id);
        Task<Response> GetPermitTypeMaster_PermitTypeMasterListProfile(Request request);
        Task<IEnumerable<PermitTypeMasterReferenceResponse>> GetPermitTypeMasterReferencesAsync(Int32 permittypemasterId);
        Task<CreationResponseModel<Int32>>CreatePermitTypeMaster(PermitTypeMasterModel permittypemaster);
        Task<CreationResponseModel<Int32>>UpdatePermitTypeMaster(PermitTypeMasterModel permittypemaster);
        Task<bool>DeletePermitTypeMaster(Int32 id);
        Task<CreationResponseModel<Int32>>CreatePermitTypeMasterForm(PermitTypeMasterModel permittypemaster);
        Task<CreationResponseModel<Int32>>UpdatePermitTypeMasterForm(PermitTypeMasterModel permittypemaster);
    }
}
