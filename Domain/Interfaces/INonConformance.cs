using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.NonConformance;
using DTOs.NonConformance;

namespace Interfaces
    {
    public interface INonConformance
    {
        Task<Response>GetNonConformance(Request request);
        Task<List<NonConformanceModel>> GetAllNonConformance();
        Task<NonConformanceModel?> GetNonConformanceById(Int32 id);
        Task<Response> GetNonConformance_NonConformanceListProfile(Request request);
        Task<IEnumerable<NonConformanceReferenceResponse>> GetNonConformanceReferencesAsync(Int32 nonconformanceId);
        Task<CreationResponseModel<Int32>>CreateNonConformance(NonConformanceModel nonconformance);
        Task<CreationResponseModel<Int32>>UpdateNonConformance(NonConformanceModel nonconformance);
        Task<bool>DeleteNonConformance(Int32 id);
        Task<CreationResponseModel<Int32>>CreateNonConformanceForm(NonConformanceModel nonconformance);
        Task<CreationResponseModel<Int32>>UpdateNonConformanceForm(NonConformanceModel nonconformance);
    }
}
