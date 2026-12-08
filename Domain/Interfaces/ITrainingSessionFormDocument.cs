using Entities.Models.TrainingSession;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.TrainingSessionFormDocument;

namespace Interfaces
{
    public interface ITrainingSessionFormDocument
    {
        Task<int> Create(TrainingSessionFormDocumentModel document);
        Task<bool> Update(TrainingSessionFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<TrainingSessionFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
