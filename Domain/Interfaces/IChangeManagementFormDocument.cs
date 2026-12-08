using Entities.Models.ChangeManagement;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.ChangeManagementFormDocument;

namespace Interfaces
{
    public interface IChangeManagementFormDocument
    {
        Task<int> Create(ChangeManagementFormDocumentModel document);
        Task<bool> Update(ChangeManagementFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<ChangeManagementFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
