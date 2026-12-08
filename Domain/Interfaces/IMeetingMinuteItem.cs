using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.MeetingMinuteItem;
using DTOs.MeetingMinuteItem;

namespace Interfaces
    {
    public interface IMeetingMinuteItem
    {
        Task<Response>GetMeetingMinuteItem(Request request);
        Task<List<MeetingMinuteItemModel>> GetAllMeetingMinuteItem();
        Task<MeetingMinuteItemModel?> GetMeetingMinuteItemById(Int32 id);
        Task<Response> GetMeetingMinuteItem_MeetingMinuteItemListProfile(Request request);
        Task<IEnumerable<MeetingMinuteItemReferenceResponse>> GetMeetingMinuteItemReferencesAsync(Int32 meetingminuteitemId);
        Task<CreationResponseModel<Int32>>CreateMeetingMinuteItem(MeetingMinuteItemModel meetingminuteitem);
        Task<CreationResponseModel<Int32>>UpdateMeetingMinuteItem(MeetingMinuteItemModel meetingminuteitem);
        Task<bool>DeleteMeetingMinuteItem(Int32 id);
        Task<CreationResponseModel<Int32>>CreateMeetingMinuteItemForm(MeetingMinuteItemModel meetingminuteitem);
        Task<CreationResponseModel<Int32>>UpdateMeetingMinuteItemForm(MeetingMinuteItemModel meetingminuteitem);
    }
}
