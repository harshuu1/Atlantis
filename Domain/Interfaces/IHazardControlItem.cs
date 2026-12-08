using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.HazardControlItem;
using DTOs.HazardControlItem;

namespace Interfaces
    {
    public interface IHazardControlItem
    {
        Task<Response>GetHazardControlItem(Request request);
        Task<List<HazardControlItemModel>> GetAllHazardControlItem();
        Task<HazardControlItemModel?> GetHazardControlItemById(Int32 id);
        Task<Response> GetHazardControlItem_HazardControlItemListProfile(Request request);
        Task<IEnumerable<HazardControlItemReferenceResponse>> GetHazardControlItemReferencesAsync(Int32 hazardcontrolitemId);
        Task<CreationResponseModel<Int32>>CreateHazardControlItem(HazardControlItemModel hazardcontrolitem);
        Task<CreationResponseModel<Int32>>UpdateHazardControlItem(HazardControlItemModel hazardcontrolitem);
        Task<bool>DeleteHazardControlItem(Int32 id);
        Task<CreationResponseModel<Int32>>CreateHazardControlItemForm(HazardControlItemModel hazardcontrolitem);
        Task<CreationResponseModel<Int32>>UpdateHazardControlItemForm(HazardControlItemModel hazardcontrolitem);
    }
}
