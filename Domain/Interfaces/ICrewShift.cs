using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.CrewShift;
using DTOs.CrewShift;

namespace Interfaces
    {
    public interface ICrewShift
    {
        Task<Response>GetCrewShift(Request request);
        Task<List<CrewShiftModel>> GetAllCrewShift();
        Task<CrewShiftModel?> GetCrewShiftById(Int32 id);
        Task<Response> GetCrewShift_CrewShiftListProfile(Request request);
        Task<IEnumerable<CrewShiftReferenceResponse>> GetCrewShiftReferencesAsync(Int32 crewshiftId);
        Task<CreationResponseModel<Int32>>CreateCrewShift(CrewShiftModel crewshift);
        Task<CreationResponseModel<Int32>>UpdateCrewShift(CrewShiftModel crewshift);
        Task<bool>DeleteCrewShift(Int32 id);
        Task<CreationResponseModel<Int32>>CreateCrewShiftForm(CrewShiftModel crewshift);
        Task<CreationResponseModel<Int32>>UpdateCrewShiftForm(CrewShiftModel crewshift);
    }
}
