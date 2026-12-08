using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.EmployeeCertification;
using DTOs.EmployeeCertification;

namespace Interfaces
    {
    public interface IEmployeeCertification
    {
        Task<Response>GetEmployeeCertification(Request request);
        Task<List<EmployeeCertificationModel>> GetAllEmployeeCertification();
        Task<EmployeeCertificationModel?> GetEmployeeCertificationById(Int32 id);
        Task<Response> GetEmployeeCertification_EmployeeCertificationListProfile(Request request);
        Task<IEnumerable<EmployeeCertificationReferenceResponse>> GetEmployeeCertificationReferencesAsync(Int32 employeecertificationId);
        Task<CreationResponseModel<Int32>>CreateEmployeeCertification(EmployeeCertificationModel employeecertification);
        Task<CreationResponseModel<Int32>>UpdateEmployeeCertification(EmployeeCertificationModel employeecertification);
        Task<bool>DeleteEmployeeCertification(Int32 id);
        Task<CreationResponseModel<Int32>>CreateEmployeeCertificationForm(EmployeeCertificationModel employeecertification);
        Task<CreationResponseModel<Int32>>UpdateEmployeeCertificationForm(EmployeeCertificationModel employeecertification);
    }
}
