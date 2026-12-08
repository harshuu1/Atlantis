using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.MedicalClinicLog;
using DTOs.MedicalClinicLog;

namespace Interfaces
    {
    public interface IMedicalClinicLog
    {
        Task<Response>GetMedicalClinicLog(Request request);
        Task<List<MedicalClinicLogModel>> GetAllMedicalClinicLog();
        Task<MedicalClinicLogModel?> GetMedicalClinicLogById(Int32 id);
        Task<Response> GetMedicalClinicLog_MedicalClinicLogListProfile(Request request);
        Task<IEnumerable<MedicalClinicLogReferenceResponse>> GetMedicalClinicLogReferencesAsync(Int32 medicalcliniclogId);
        Task<CreationResponseModel<Int32>>CreateMedicalClinicLog(MedicalClinicLogModel medicalcliniclog);
        Task<CreationResponseModel<Int32>>UpdateMedicalClinicLog(MedicalClinicLogModel medicalcliniclog);
        Task<bool>DeleteMedicalClinicLog(Int32 id);
        Task<CreationResponseModel<Int32>>CreateMedicalClinicLogForm(MedicalClinicLogModel medicalcliniclog);
        Task<CreationResponseModel<Int32>>UpdateMedicalClinicLogForm(MedicalClinicLogModel medicalcliniclog);
    }
}
