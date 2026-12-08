using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.BusinessUnit;
using DTOs.BusinessUnit;

namespace Interfaces
    {
    public interface IBusinessUnit
    {
        Task<Response>GetBusinessUnit(Request request);
        Task<List<BusinessUnitModel>> GetAllBusinessUnit();
        Task<BusinessUnitModel?> GetBusinessUnitById(Int32 id);
        Task<Response> GetBusinessUnit_BusinessUnitListProfile(Request request);
        Task<IEnumerable<BusinessUnitReferenceResponse>> GetBusinessUnitReferencesAsync(Int32 businessunitId);
        Task<CreationResponseModel<Int32>>CreateBusinessUnit(BusinessUnitModel businessunit);
        Task<CreationResponseModel<Int32>>UpdateBusinessUnit(BusinessUnitModel businessunit);
        Task<bool>DeleteBusinessUnit(Int32 id);
        Task<CreationResponseModel<Int32>>CreateBusinessUnitForm(BusinessUnitModel businessunit);
        Task<CreationResponseModel<Int32>>UpdateBusinessUnitForm(BusinessUnitModel businessunit);
    }
}
