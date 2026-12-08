using Entities.Models.RiskAssessment;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.RiskAssessmentFormDocument;

namespace Interfaces
{
    public interface IRiskAssessmentFormDocument
    {
        Task<int> Create(RiskAssessmentFormDocumentModel document);
        Task<bool> Update(RiskAssessmentFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<RiskAssessmentFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
