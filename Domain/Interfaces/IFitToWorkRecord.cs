using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.FitToWorkRecord;
using DTOs.FitToWorkRecord;

namespace Interfaces
    {
    public interface IFitToWorkRecord
    {
        Task<Response>GetFitToWorkRecord(Request request);
        Task<List<FitToWorkRecordModel>> GetAllFitToWorkRecord();
        Task<FitToWorkRecordModel?> GetFitToWorkRecordById(Int32 id);
        Task<Response> GetFitToWorkRecord_FitToWorkRecordListProfile(Request request);
        Task<IEnumerable<FitToWorkRecordReferenceResponse>> GetFitToWorkRecordReferencesAsync(Int32 fittoworkrecordId);
        Task<CreationResponseModel<Int32>>CreateFitToWorkRecord(FitToWorkRecordModel fittoworkrecord);
        Task<CreationResponseModel<Int32>>UpdateFitToWorkRecord(FitToWorkRecordModel fittoworkrecord);
        Task<bool>DeleteFitToWorkRecord(Int32 id);
        Task<CreationResponseModel<Int32>>CreateFitToWorkRecordForm(FitToWorkRecordModel fittoworkrecord);
        Task<CreationResponseModel<Int32>>UpdateFitToWorkRecordForm(FitToWorkRecordModel fittoworkrecord);
    }
}
