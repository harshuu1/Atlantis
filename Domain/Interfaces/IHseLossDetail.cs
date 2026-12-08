using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.HseLossDetail;
using DTOs.HseLossDetail;

namespace Interfaces
    {
    public interface IHseLossDetail
    {
        Task<Response>GetHseLossDetail(Request request);
        Task<List<HseLossDetailModel>> GetAllHseLossDetail();
        Task<HseLossDetailModel?> GetHseLossDetailById(Int32 id);
        Task<Response> GetHseLossDetail_HseLossDetailListProfile(Request request);
        Task<IEnumerable<HseLossDetailReferenceResponse>> GetHseLossDetailReferencesAsync(Int32 hselossdetailId);
        Task<CreationResponseModel<Int32>>CreateHseLossDetail(HseLossDetailModel hselossdetail);
        Task<CreationResponseModel<Int32>>UpdateHseLossDetail(HseLossDetailModel hselossdetail);
        Task<bool>DeleteHseLossDetail(Int32 id);
        Task<CreationResponseModel<Int32>>CreateHseLossDetailForm(HseLossDetailModel hselossdetail);
        Task<CreationResponseModel<Int32>>UpdateHseLossDetailForm(HseLossDetailModel hselossdetail);
    }
}
