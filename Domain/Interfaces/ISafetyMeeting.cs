using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.SafetyMeeting;
using DTOs.SafetyMeeting;

namespace Interfaces
    {
    public interface ISafetyMeeting
    {
        Task<Response>GetSafetyMeeting(Request request);
        Task<List<SafetyMeetingModel>> GetAllSafetyMeeting();
        Task<SafetyMeetingModel?> GetSafetyMeetingById(Int32 id);
        Task<Response> GetSafetyMeeting_SafetyMeetingListProfile(Request request);
        Task<IEnumerable<SafetyMeetingReferenceResponse>> GetSafetyMeetingReferencesAsync(Int32 safetymeetingId);
        Task<CreationResponseModel<Int32>>CreateSafetyMeeting(SafetyMeetingModel safetymeeting);
        Task<CreationResponseModel<Int32>>UpdateSafetyMeeting(SafetyMeetingModel safetymeeting);
        Task<bool>DeleteSafetyMeeting(Int32 id);
        Task<CreationResponseModel<Int32>>CreateSafetyMeetingForm(SafetyMeetingModel safetymeeting);
        Task<CreationResponseModel<Int32>>UpdateSafetyMeetingForm(SafetyMeetingModel safetymeeting);
    }
}
