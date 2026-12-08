using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.PermitPrecaution;
using DTOs.PermitPrecaution;

namespace Interfaces
    {
    public interface IPermitPrecaution
    {
        Task<Response>GetPermitPrecaution(Request request);
        Task<List<PermitPrecautionModel>> GetAllPermitPrecaution();
        Task<PermitPrecautionModel?> GetPermitPrecautionById(Int32 id);
        Task<Response> GetPermitPrecaution_PermitPrecautionListProfile(Request request);
        Task<IEnumerable<PermitPrecautionReferenceResponse>> GetPermitPrecautionReferencesAsync(Int32 permitprecautionId);
        Task<CreationResponseModel<Int32>>CreatePermitPrecaution(PermitPrecautionModel permitprecaution);
        Task<CreationResponseModel<Int32>>UpdatePermitPrecaution(PermitPrecautionModel permitprecaution);
        Task<bool>DeletePermitPrecaution(Int32 id);
        Task<CreationResponseModel<Int32>>CreatePermitPrecautionForm(PermitPrecautionModel permitprecaution);
        Task<CreationResponseModel<Int32>>UpdatePermitPrecautionForm(PermitPrecautionModel permitprecaution);
    }
}
