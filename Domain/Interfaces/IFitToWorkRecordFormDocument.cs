using Entities.Models.FitToWorkRecord;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.FitToWorkRecordFormDocument;

namespace Interfaces
{
    public interface IFitToWorkRecordFormDocument
    {
        Task<int> Create(FitToWorkRecordFormDocumentModel document);
        Task<bool> Update(FitToWorkRecordFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<FitToWorkRecordFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
