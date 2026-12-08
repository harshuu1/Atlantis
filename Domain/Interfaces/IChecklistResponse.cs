using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ChecklistResponse;
using DTOs.ChecklistResponse;

namespace Interfaces
    {
    public interface IChecklistResponse
    {
        Task<Response>GetChecklistResponse(Request request);
        Task<List<ChecklistResponseModel>> GetAllChecklistResponse();
        Task<ChecklistResponseModel?> GetChecklistResponseById(Int32 id);
        Task<Response> GetChecklistResponse_ChecklistResponseListProfile(Request request);
        Task<IEnumerable<ChecklistResponseReferenceResponse>> GetChecklistResponseReferencesAsync(Int32 checklistresponseId);
        Task<CreationResponseModel<Int32>>CreateChecklistResponse(ChecklistResponseModel checklistresponse);
        Task<CreationResponseModel<Int32>>UpdateChecklistResponse(ChecklistResponseModel checklistresponse);
        Task<bool>DeleteChecklistResponse(Int32 id);
        Task<CreationResponseModel<Int32>>CreateChecklistResponseForm(ChecklistResponseModel checklistresponse);
        Task<CreationResponseModel<Int32>>UpdateChecklistResponseForm(ChecklistResponseModel checklistresponse);
    }
}
