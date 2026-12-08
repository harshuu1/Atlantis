using Entities.Models.PermitToWork;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.PermitToWorkFormDocument;

namespace Interfaces
{
    public interface IPermitToWorkFormDocument
    {
        Task<int> Create(PermitToWorkFormDocumentModel document);
        Task<bool> Update(PermitToWorkFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<PermitToWorkFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
