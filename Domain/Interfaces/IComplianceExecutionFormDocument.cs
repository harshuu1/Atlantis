using Entities.Models.ComplianceExecution;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.ComplianceExecutionFormDocument;

namespace Interfaces
{
    public interface IComplianceExecutionFormDocument
    {
        Task<int> Create(ComplianceExecutionFormDocumentModel document);
        Task<bool> Update(ComplianceExecutionFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<ComplianceExecutionFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
