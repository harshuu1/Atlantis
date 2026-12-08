using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.RiskAssessment;
using DTOs.RiskAssessment;

namespace Interfaces
    {
    public interface IRiskAssessment
    {
        Task<Response>GetRiskAssessment(Request request);
        Task<List<RiskAssessmentModel>> GetAllRiskAssessment();
        Task<RiskAssessmentModel?> GetRiskAssessmentById(Int32 id);
        Task<Response> GetRiskAssessment_RiskAssessmentListProfile(Request request);
        Task<IEnumerable<RiskAssessmentReferenceResponse>> GetRiskAssessmentReferencesAsync(Int32 riskassessmentId);
        Task<CreationResponseModel<Int32>>CreateRiskAssessment(RiskAssessmentModel riskassessment);
        Task<CreationResponseModel<Int32>>UpdateRiskAssessment(RiskAssessmentModel riskassessment);
        Task<bool>DeleteRiskAssessment(Int32 id);
        Task<CreationResponseModel<Int32>>CreateRiskAssessmentForm(RiskAssessmentModel riskassessment);
        Task<CreationResponseModel<Int32>>UpdateRiskAssessmentForm(RiskAssessmentModel riskassessment);
    }
}
