using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.RiskMatrixBand;
using DTOs.RiskMatrixBand;

namespace Interfaces
    {
    public interface IRiskMatrixBand
    {
        Task<Response>GetRiskMatrixBand(Request request);
        Task<List<RiskMatrixBandModel>> GetAllRiskMatrixBand();
        Task<RiskMatrixBandModel?> GetRiskMatrixBandById(Int32 id);
        Task<Response> GetRiskMatrixBand_RiskMatrixBandListProfile(Request request);
        Task<IEnumerable<RiskMatrixBandReferenceResponse>> GetRiskMatrixBandReferencesAsync(Int32 riskmatrixbandId);
        Task<CreationResponseModel<Int32>>CreateRiskMatrixBand(RiskMatrixBandModel riskmatrixband);
        Task<CreationResponseModel<Int32>>UpdateRiskMatrixBand(RiskMatrixBandModel riskmatrixband);
        Task<bool>DeleteRiskMatrixBand(Int32 id);
        Task<CreationResponseModel<Int32>>CreateRiskMatrixBandForm(RiskMatrixBandModel riskmatrixband);
        Task<CreationResponseModel<Int32>>UpdateRiskMatrixBandForm(RiskMatrixBandModel riskmatrixband);
    }
}
