using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.OperationalSite;
using DTOs.OperationalSite;

namespace Interfaces
    {
    public interface IOperationalSite
    {
        Task<Response>GetOperationalSite(Request request);
        Task<List<OperationalSiteModel>> GetAllOperationalSite();
        Task<OperationalSiteModel?> GetOperationalSiteById(Int32 id);
        Task<Response> GetOperationalSite_OperationalSiteListProfile(Request request);
        Task<IEnumerable<OperationalSiteReferenceResponse>> GetOperationalSiteReferencesAsync(Int32 operationalsiteId);
        Task<CreationResponseModel<Int32>>CreateOperationalSite(OperationalSiteModel operationalsite);
        Task<CreationResponseModel<Int32>>UpdateOperationalSite(OperationalSiteModel operationalsite);
        Task<bool>DeleteOperationalSite(Int32 id);
        Task<CreationResponseModel<Int32>>CreateOperationalSiteForm(OperationalSiteModel operationalsite);
        Task<CreationResponseModel<Int32>>UpdateOperationalSiteForm(OperationalSiteModel operationalsite);
    }
}
