using Entities.Models.CoshhAssessment;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.CoshhAssessmentFormDocument;

namespace Interfaces
{
    public interface ICoshhAssessmentFormDocument
    {
        Task<int> Create(CoshhAssessmentFormDocumentModel document);
        Task<bool> Update(CoshhAssessmentFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<CoshhAssessmentFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
