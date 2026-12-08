using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.PermitPrecautionLog;
using DTOs.PermitPrecautionLog;

namespace Interfaces
    {
    public interface IPermitPrecautionLog
    {
        Task<Response>GetPermitPrecautionLog(Request request);
        Task<List<PermitPrecautionLogModel>> GetAllPermitPrecautionLog();
        Task<PermitPrecautionLogModel?> GetPermitPrecautionLogById(Int32 id);
        Task<Response> GetPermitPrecautionLog_PermitPrecautionLogListProfile(Request request);
        Task<IEnumerable<PermitPrecautionLogReferenceResponse>> GetPermitPrecautionLogReferencesAsync(Int32 permitprecautionlogId);
        Task<CreationResponseModel<Int32>>CreatePermitPrecautionLog(PermitPrecautionLogModel permitprecautionlog);
        Task<CreationResponseModel<Int32>>UpdatePermitPrecautionLog(PermitPrecautionLogModel permitprecautionlog);
        Task<bool>DeletePermitPrecautionLog(Int32 id);
        Task<CreationResponseModel<Int32>>CreatePermitPrecautionLogForm(PermitPrecautionLogModel permitprecautionlog);
        Task<CreationResponseModel<Int32>>UpdatePermitPrecautionLogForm(PermitPrecautionLogModel permitprecautionlog);
    }
}
