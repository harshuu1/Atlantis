using Entities.Models.HseSafetyAlert;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.HseSafetyAlertFormDocument;

namespace Interfaces
{
    public interface IHseSafetyAlertFormDocument
    {
        Task<int> Create(HseSafetyAlertFormDocumentModel document);
        Task<bool> Update(HseSafetyAlertFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<HseSafetyAlertFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
