using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.CompanyEntity;
using DTOs.CompanyEntity;

namespace Interfaces
    {
    public interface ICompanyEntity
    {
        Task<Response>GetCompanyEntity(Request request);
        Task<List<CompanyEntityModel>> GetAllCompanyEntity();
        Task<CompanyEntityModel?> GetCompanyEntityById(Int32 id);
        Task<Response> GetCompanyEntity_CompanyEntityListProfile(Request request);
        Task<IEnumerable<CompanyEntityReferenceResponse>> GetCompanyEntityReferencesAsync(Int32 companyentityId);
        Task<CreationResponseModel<Int32>>CreateCompanyEntity(CompanyEntityModel companyentity);
        Task<CreationResponseModel<Int32>>UpdateCompanyEntity(CompanyEntityModel companyentity);
        Task<bool>DeleteCompanyEntity(Int32 id);
        Task<CreationResponseModel<Int32>>CreateCompanyEntityForm(CompanyEntityModel companyentity);
        Task<CreationResponseModel<Int32>>UpdateCompanyEntityForm(CompanyEntityModel companyentity);
    }
}
