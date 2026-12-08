using Entities.Models.HseIncident;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.HseIncidentFormDocument;

namespace Interfaces
{
    public interface IHseIncidentFormDocument
    {
        Task<int> Create(HseIncidentFormDocumentModel document);
        Task<bool> Update(HseIncidentFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<HseIncidentFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
