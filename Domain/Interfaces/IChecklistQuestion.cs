using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ChecklistQuestion;
using DTOs.ChecklistQuestion;

namespace Interfaces
    {
    public interface IChecklistQuestion
    {
        Task<Response>GetChecklistQuestion(Request request);
        Task<List<ChecklistQuestionModel>> GetAllChecklistQuestion();
        Task<ChecklistQuestionModel?> GetChecklistQuestionById(Int32 id);
        Task<Response> GetChecklistQuestion_ChecklistQuestionListProfile(Request request);
        Task<IEnumerable<ChecklistQuestionReferenceResponse>> GetChecklistQuestionReferencesAsync(Int32 checklistquestionId);
        Task<CreationResponseModel<Int32>>CreateChecklistQuestion(ChecklistQuestionModel checklistquestion);
        Task<CreationResponseModel<Int32>>UpdateChecklistQuestion(ChecklistQuestionModel checklistquestion);
        Task<bool>DeleteChecklistQuestion(Int32 id);
        Task<CreationResponseModel<Int32>>CreateChecklistQuestionForm(ChecklistQuestionModel checklistquestion);
        Task<CreationResponseModel<Int32>>UpdateChecklistQuestionForm(ChecklistQuestionModel checklistquestion);
    }
}
