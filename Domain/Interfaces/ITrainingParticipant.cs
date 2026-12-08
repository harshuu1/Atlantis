using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.TrainingParticipant;
using DTOs.TrainingParticipant;

namespace Interfaces
    {
    public interface ITrainingParticipant
    {
        Task<Response>GetTrainingParticipant(Request request);
        Task<List<TrainingParticipantModel>> GetAllTrainingParticipant();
        Task<TrainingParticipantModel?> GetTrainingParticipantById(Int32 id);
        Task<Response> GetTrainingParticipant_TrainingParticipantListProfile(Request request);
        Task<IEnumerable<TrainingParticipantReferenceResponse>> GetTrainingParticipantReferencesAsync(Int32 trainingparticipantId);
        Task<CreationResponseModel<Int32>>CreateTrainingParticipant(TrainingParticipantModel trainingparticipant);
        Task<CreationResponseModel<Int32>>UpdateTrainingParticipant(TrainingParticipantModel trainingparticipant);
        Task<bool>DeleteTrainingParticipant(Int32 id);
        Task<CreationResponseModel<Int32>>CreateTrainingParticipantForm(TrainingParticipantModel trainingparticipant);
        Task<CreationResponseModel<Int32>>UpdateTrainingParticipantForm(TrainingParticipantModel trainingparticipant);
    }
}
