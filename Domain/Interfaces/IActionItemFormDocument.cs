using Entities.Models.ActionItem;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.ActionItemFormDocument;

namespace Interfaces
{
    public interface IActionItemFormDocument
    {
        Task<int> Create(ActionItemFormDocumentModel document);
        Task<bool> Update(ActionItemFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<ActionItemFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
