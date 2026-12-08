using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.IncidentCategory;
using DTOs.IncidentCategory;

namespace Interfaces
    {
    public interface IIncidentCategory
    {
        Task<Response>GetIncidentCategory(Request request);
        Task<List<IncidentCategoryModel>> GetAllIncidentCategory();
        Task<IncidentCategoryModel?> GetIncidentCategoryById(Int32 id);
        Task<Response> GetIncidentCategory_IncidentCategoryListProfile(Request request);
        Task<IEnumerable<IncidentCategoryReferenceResponse>> GetIncidentCategoryReferencesAsync(Int32 incidentcategoryId);
        Task<CreationResponseModel<Int32>>CreateIncidentCategory(IncidentCategoryModel incidentcategory);
        Task<CreationResponseModel<Int32>>UpdateIncidentCategory(IncidentCategoryModel incidentcategory);
        Task<bool>DeleteIncidentCategory(Int32 id);
        Task<CreationResponseModel<Int32>>CreateIncidentCategoryForm(IncidentCategoryModel incidentcategory);
        Task<CreationResponseModel<Int32>>UpdateIncidentCategoryForm(IncidentCategoryModel incidentcategory);
    }
}
