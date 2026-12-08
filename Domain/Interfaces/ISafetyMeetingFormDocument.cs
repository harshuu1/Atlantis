using Entities.Models.SafetyMeeting;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.SafetyMeetingFormDocument;

namespace Interfaces
{
    public interface ISafetyMeetingFormDocument
    {
        Task<int> Create(SafetyMeetingFormDocumentModel document);
        Task<bool> Update(SafetyMeetingFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<SafetyMeetingFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
