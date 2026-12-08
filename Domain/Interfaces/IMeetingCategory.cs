using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.MeetingCategory;
using DTOs.MeetingCategory;

namespace Interfaces
    {
    public interface IMeetingCategory
    {
        Task<Response>GetMeetingCategory(Request request);
        Task<List<MeetingCategoryModel>> GetAllMeetingCategory();
        Task<MeetingCategoryModel?> GetMeetingCategoryById(Int32 id);
        Task<Response> GetMeetingCategory_MeetingCategoryListProfile(Request request);
        Task<IEnumerable<MeetingCategoryReferenceResponse>> GetMeetingCategoryReferencesAsync(Int32 meetingcategoryId);
        Task<CreationResponseModel<Int32>>CreateMeetingCategory(MeetingCategoryModel meetingcategory);
        Task<CreationResponseModel<Int32>>UpdateMeetingCategory(MeetingCategoryModel meetingcategory);
        Task<bool>DeleteMeetingCategory(Int32 id);
        Task<CreationResponseModel<Int32>>CreateMeetingCategoryForm(MeetingCategoryModel meetingcategory);
        Task<CreationResponseModel<Int32>>UpdateMeetingCategoryForm(MeetingCategoryModel meetingcategory);
    }
}
