using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.SafeTrackObservation;
using DTOs.SafeTrackObservation;

namespace Interfaces
    {
    public interface ISafeTrackObservation
    {
        Task<Response>GetSafeTrackObservation(Request request);
        Task<List<SafeTrackObservationModel>> GetAllSafeTrackObservation();
        Task<SafeTrackObservationModel?> GetSafeTrackObservationById(Int32 id);
        Task<Response> GetSafeTrackObservation_SafeTrackObservationListProfile(Request request);
        Task<IEnumerable<SafeTrackObservationReferenceResponse>> GetSafeTrackObservationReferencesAsync(Int32 safetrackobservationId);
        Task<CreationResponseModel<Int32>>CreateSafeTrackObservation(SafeTrackObservationModel safetrackobservation);
        Task<CreationResponseModel<Int32>>UpdateSafeTrackObservation(SafeTrackObservationModel safetrackobservation);
        Task<bool>DeleteSafeTrackObservation(Int32 id);

        // Observationcategory Mapping Methods
        Task DeleteSafeTrackObservation_ObservationTypesMappingsBySafeTrackObservationId(Int32 safetrackobservationId);
        Task SaveSafeTrackObservation_ObservationTypesMappings(List<SafeTrackObservation_ObservationTypesModel> mappings);

        Task<CreationResponseModel<Int32>>CreateSafeTrackObservationForm(SafeTrackObservationModel safetrackobservation);
        Task<CreationResponseModel<Int32>>UpdateSafeTrackObservationForm(SafeTrackObservationModel safetrackobservation);
    }
}
