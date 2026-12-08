using Entities.Models.ControlledLibraryDoc;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.ControlledLibraryDocFormDocument;

namespace Interfaces
{
    public interface IControlledLibraryDocFormDocument
    {
        Task<int> Create(ControlledLibraryDocFormDocumentModel document);
        Task<bool> Update(ControlledLibraryDocFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<ControlledLibraryDocFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
