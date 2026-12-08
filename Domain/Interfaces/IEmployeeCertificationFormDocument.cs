using Entities.Models.EmployeeCertification;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.EmployeeCertificationFormDocument;

namespace Interfaces
{
    public interface IEmployeeCertificationFormDocument
    {
        Task<int> Create(EmployeeCertificationFormDocumentModel document);
        Task<bool> Update(EmployeeCertificationFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<EmployeeCertificationFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
