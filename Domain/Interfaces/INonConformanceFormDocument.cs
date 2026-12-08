using Entities.Models.NonConformance;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.NonConformanceFormDocument;

namespace Interfaces
{
    public interface INonConformanceFormDocument
    {
        Task<int> Create(NonConformanceFormDocumentModel document);
        Task<bool> Update(NonConformanceFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<NonConformanceFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
