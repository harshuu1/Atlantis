using Entities.Models.Employee;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.EmployeeMasterFormDocument;

namespace Interfaces
{
    public interface IEmployeeMasterFormDocument
    {
        Task<int> Create(EmployeeMasterFormDocumentModel document);
        Task<bool> Update(EmployeeMasterFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<EmployeeMasterFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
