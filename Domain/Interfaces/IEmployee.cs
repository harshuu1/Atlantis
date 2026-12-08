using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Employee;
using DTOs.Employee;

namespace Interfaces
    {
    public interface IEmployee
    {
        Task<Response>GetEmployee(Request request);
        Task<List<EmployeeModel>> GetAllEmployee();
        Task<EmployeeModel?> GetEmployeeById(Int32 id);
        Task<Response> GetEmployee_EmployeeListProfile(Request request);
        Task<IEnumerable<EmployeeReferenceResponse>> GetEmployeeReferencesAsync(Int32 employeeId);
        Task<CreationResponseModel<Int32>>CreateEmployee(EmployeeModel employee);
        Task<CreationResponseModel<Int32>>UpdateEmployee(EmployeeModel employee);
        Task<bool>DeleteEmployee(Int32 id);
        Task<CreationResponseModel<Int32>>CreateEmployeeMasterForm(EmployeeModel employee);
        Task<CreationResponseModel<Int32>>UpdateEmployeeMasterForm(EmployeeModel employee);
    }
}
