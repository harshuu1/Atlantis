using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ActionPriority;
using DTOs.ActionPriority;

namespace Interfaces
    {
    public interface IActionPriority
    {
        Task<Response>GetActionPriority(Request request);
        Task<List<ActionPriorityModel>> GetAllActionPriority();
        Task<ActionPriorityModel?> GetActionPriorityById(Int32 id);
        Task<Response> GetActionPriority_ActionPriorityListProfile(Request request);
        Task<IEnumerable<ActionPriorityReferenceResponse>> GetActionPriorityReferencesAsync(Int32 actionpriorityId);
        Task<CreationResponseModel<Int32>>CreateActionPriority(ActionPriorityModel actionpriority);
        Task<CreationResponseModel<Int32>>UpdateActionPriority(ActionPriorityModel actionpriority);
        Task<bool>DeleteActionPriority(Int32 id);
        Task<CreationResponseModel<Int32>>CreateActionPriorityForm(ActionPriorityModel actionpriority);
        Task<CreationResponseModel<Int32>>UpdateActionPriorityForm(ActionPriorityModel actionpriority);
    }
}
