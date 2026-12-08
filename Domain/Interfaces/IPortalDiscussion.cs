using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.PortalDiscussion;
using DTOs.PortalDiscussion;

namespace Interfaces
    {
    public interface IPortalDiscussion
    {
        Task<Response>GetPortalDiscussion(Request request);
        Task<List<PortalDiscussionModel>> GetAllPortalDiscussion();
        Task<PortalDiscussionModel?> GetPortalDiscussionById(Int32 id);
        Task<Response> GetPortalDiscussion_PortalDiscussionListProfile(Request request);
        Task<IEnumerable<PortalDiscussionReferenceResponse>> GetPortalDiscussionReferencesAsync(Int32 portaldiscussionId);
        Task<CreationResponseModel<Int32>>CreatePortalDiscussion(PortalDiscussionModel portaldiscussion);
        Task<CreationResponseModel<Int32>>UpdatePortalDiscussion(PortalDiscussionModel portaldiscussion);
        Task<bool>DeletePortalDiscussion(Int32 id);
        Task<CreationResponseModel<Int32>>CreatePortalDiscussionForm(PortalDiscussionModel portaldiscussion);
        Task<CreationResponseModel<Int32>>UpdatePortalDiscussionForm(PortalDiscussionModel portaldiscussion);
    }
}
