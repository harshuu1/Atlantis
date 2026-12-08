using Entities.Models.ServiceQualityEvent;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.ServiceQualityEventFormDocument;

namespace Interfaces
{
    public interface IServiceQualityEventFormDocument
    {
        Task<int> Create(ServiceQualityEventFormDocumentModel document);
        Task<bool> Update(ServiceQualityEventFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<ServiceQualityEventFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
