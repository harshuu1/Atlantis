using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.RootCauseFactor;
using DTOs.RootCauseFactor;

namespace Interfaces
    {
    public interface IRootCauseFactor
    {
        Task<Response>GetRootCauseFactor(Request request);
        Task<List<RootCauseFactorModel>> GetAllRootCauseFactor();
        Task<RootCauseFactorModel?> GetRootCauseFactorById(Int32 id);
        Task<Response> GetRootCauseFactor_RootCauseFactorListProfile(Request request);
        Task<IEnumerable<RootCauseFactorReferenceResponse>> GetRootCauseFactorReferencesAsync(Int32 rootcausefactorId);
        Task<CreationResponseModel<Int32>>CreateRootCauseFactor(RootCauseFactorModel rootcausefactor);
        Task<CreationResponseModel<Int32>>UpdateRootCauseFactor(RootCauseFactorModel rootcausefactor);
        Task<bool>DeleteRootCauseFactor(Int32 id);
        Task<CreationResponseModel<Int32>>CreateRootCauseFactorForm(RootCauseFactorModel rootcausefactor);
        Task<CreationResponseModel<Int32>>UpdateRootCauseFactorForm(RootCauseFactorModel rootcausefactor);
    }
}
