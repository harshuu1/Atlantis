using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ActionItem;
using DTOs.ActionItem;

namespace Interfaces
    {
    public interface IActionItem
    {
        Task<Response>GetActionItem(Request request);
        Task<List<ActionItemModel>> GetAllActionItem();
        Task<ActionItemModel?> GetActionItemById(Int32 id);
        Task<Response> GetActionItem_ActionItemListProfile(Request request);
        Task<IEnumerable<ActionItemReferenceResponse>> GetActionItemReferencesAsync(Int32 actionitemId);
        Task<CreationResponseModel<Int32>>CreateActionItem(ActionItemModel actionitem);
        Task<CreationResponseModel<Int32>>UpdateActionItem(ActionItemModel actionitem);
        Task<bool>DeleteActionItem(Int32 id);
        Task<CreationResponseModel<Int32>>CreateActionItemForm(ActionItemModel actionitem);
        Task<CreationResponseModel<Int32>>UpdateActionItemForm(ActionItemModel actionitem);
    }
}
