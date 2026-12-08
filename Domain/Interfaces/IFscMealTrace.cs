using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.FscMealTrace;
using DTOs.FscMealTrace;

namespace Interfaces
    {
    public interface IFscMealTrace
    {
        Task<Response>GetFscMealTrace(Request request);
        Task<List<FscMealTraceModel>> GetAllFscMealTrace();
        Task<FscMealTraceModel?> GetFscMealTraceById(Int32 id);
        Task<Response> GetFscMealTrace_FscMealTraceListProfile(Request request);
        Task<IEnumerable<FscMealTraceReferenceResponse>> GetFscMealTraceReferencesAsync(Int32 fscmealtraceId);
        Task<CreationResponseModel<Int32>>CreateFscMealTrace(FscMealTraceModel fscmealtrace);
        Task<CreationResponseModel<Int32>>UpdateFscMealTrace(FscMealTraceModel fscmealtrace);
        Task<bool>DeleteFscMealTrace(Int32 id);
        Task<CreationResponseModel<Int32>>CreateFscMealTraceForm(FscMealTraceModel fscmealtrace);
        Task<CreationResponseModel<Int32>>UpdateFscMealTraceForm(FscMealTraceModel fscmealtrace);
    }
}
