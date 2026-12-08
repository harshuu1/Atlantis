using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.CoshhAssessment;
using DTOs.CoshhAssessment;

namespace Interfaces
    {
    public interface ICoshhAssessment
    {
        Task<Response>GetCoshhAssessment(Request request);
        Task<List<CoshhAssessmentModel>> GetAllCoshhAssessment();
        Task<CoshhAssessmentModel?> GetCoshhAssessmentById(Int32 id);
        Task<Response> GetCoshhAssessment_CoshhAssessmentListProfile(Request request);
        Task<IEnumerable<CoshhAssessmentReferenceResponse>> GetCoshhAssessmentReferencesAsync(Int32 coshhassessmentId);
        Task<CreationResponseModel<Int32>>CreateCoshhAssessment(CoshhAssessmentModel coshhassessment);
        Task<CreationResponseModel<Int32>>UpdateCoshhAssessment(CoshhAssessmentModel coshhassessment);
        Task<bool>DeleteCoshhAssessment(Int32 id);
        Task<CreationResponseModel<Int32>>CreateCoshhAssessmentForm(CoshhAssessmentModel coshhassessment);
        Task<CreationResponseModel<Int32>>UpdateCoshhAssessmentForm(CoshhAssessmentModel coshhassessment);
    }
}
