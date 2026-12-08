using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ComplianceExecution;
using DTOs.ComplianceExecution;

namespace Interfaces
    {
    public interface IComplianceExecution
    {
        Task<Response>GetComplianceExecution(Request request);
        Task<List<ComplianceExecutionModel>> GetAllComplianceExecution();
        Task<ComplianceExecutionModel?> GetComplianceExecutionById(Int32 id);
        Task<Response> GetComplianceExecution_ComplianceExecutionListProfile(Request request);
        Task<IEnumerable<ComplianceExecutionReferenceResponse>> GetComplianceExecutionReferencesAsync(Int32 complianceexecutionId);
        Task<CreationResponseModel<Int32>>CreateComplianceExecution(ComplianceExecutionModel complianceexecution);
        Task<CreationResponseModel<Int32>>UpdateComplianceExecution(ComplianceExecutionModel complianceexecution);
        Task<bool>DeleteComplianceExecution(Int32 id);
        Task<CreationResponseModel<Int32>>CreateComplianceExecutionForm(ComplianceExecutionModel complianceexecution);
        Task<CreationResponseModel<Int32>>UpdateComplianceExecutionForm(ComplianceExecutionModel complianceexecution);
    }
}
