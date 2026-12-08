using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.WorkLocation;
using DTOs.WorkLocation;

namespace Interfaces
    {
    public interface IWorkLocation
    {
        Task<Response>GetWorkLocation(Request request);
        Task<List<WorkLocationModel>> GetAllWorkLocation();
        Task<WorkLocationModel?> GetWorkLocationById(Int32 id);
        Task<Response> GetWorkLocation_WorkLocationListProfile(Request request);
        Task<IEnumerable<WorkLocationReferenceResponse>> GetWorkLocationReferencesAsync(Int32 worklocationId);
        Task<CreationResponseModel<Int32>>CreateWorkLocation(WorkLocationModel worklocation);
        Task<CreationResponseModel<Int32>>UpdateWorkLocation(WorkLocationModel worklocation);
        Task<bool>DeleteWorkLocation(Int32 id);
        Task<CreationResponseModel<Int32>>CreateWorkLocationForm(WorkLocationModel worklocation);
        Task<CreationResponseModel<Int32>>UpdateWorkLocationForm(WorkLocationModel worklocation);
    }
}
