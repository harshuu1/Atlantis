using Entities.Models.HseInvestigation;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.HseInvestigationFormDocument;

namespace Interfaces
{
    public interface IHseInvestigationFormDocument
    {
        Task<int> Create(HseInvestigationFormDocumentModel document);
        Task<bool> Update(HseInvestigationFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<HseInvestigationFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
