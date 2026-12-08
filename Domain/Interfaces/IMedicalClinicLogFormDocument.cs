using Entities.Models.MedicalClinicLog;
using Entities.Models.Request;
using Entities.Models.Response;
using DTOs.MedicalClinicLogFormDocument;

namespace Interfaces
{
    public interface IMedicalClinicLogFormDocument
    {
        Task<int> Create(MedicalClinicLogFormDocumentModel document);
        Task<bool> Update(MedicalClinicLogFormDocumentModel document);
        Task<bool> Delete(int id);
        Task<MedicalClinicLogFormDocumentDTO?> GetById(int id);
        Task<Response> GetAll(Request request, int id);
    }
}
