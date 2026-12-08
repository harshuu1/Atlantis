using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.TrainingSession;
using DTOs.TrainingSession;

namespace Interfaces
    {
    public interface ITrainingSession
    {
        Task<Response>GetTrainingSession(Request request);
        Task<List<TrainingSessionModel>> GetAllTrainingSession();
        Task<TrainingSessionModel?> GetTrainingSessionById(Int32 id);
        Task<Response> GetTrainingSession_TrainingSessionListProfile(Request request);
        Task<IEnumerable<TrainingSessionReferenceResponse>> GetTrainingSessionReferencesAsync(Int32 trainingsessionId);
        Task<CreationResponseModel<Int32>>CreateTrainingSession(TrainingSessionModel trainingsession);
        Task<CreationResponseModel<Int32>>UpdateTrainingSession(TrainingSessionModel trainingsession);
        Task<bool>DeleteTrainingSession(Int32 id);
        Task<CreationResponseModel<Int32>>CreateTrainingSessionForm(TrainingSessionModel trainingsession);
        Task<CreationResponseModel<Int32>>UpdateTrainingSessionForm(TrainingSessionModel trainingsession);
    }
}
