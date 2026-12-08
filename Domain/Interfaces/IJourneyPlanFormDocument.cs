using Entities.Models.JourneyPlan;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.JourneyPlanFormDocument;

namespace Interfaces
{
    public interface IJourneyPlanFormDocument
    {
        Task<int> Create(JourneyPlanFormDocumentModel document);
        Task<bool> Update(JourneyPlanFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<JourneyPlanFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
