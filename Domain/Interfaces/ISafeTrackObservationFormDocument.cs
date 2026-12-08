using Entities.Models.SafeTrackObservation;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.SafeTrackObservationFormDocument;

namespace Interfaces
{
    public interface ISafeTrackObservationFormDocument
    {
        Task<int> Create(SafeTrackObservationFormDocumentModel document);
        Task<bool> Update(SafeTrackObservationFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<SafeTrackObservationFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
