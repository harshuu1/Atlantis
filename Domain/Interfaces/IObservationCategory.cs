using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.ObservationCategory;
using DTOs.ObservationCategory;

namespace Interfaces
    {
    public interface IObservationCategory
    {
        Task<Response>GetObservationCategory(Request request);
        Task<List<ObservationCategoryModel>> GetAllObservationCategory();
        Task<ObservationCategoryModel?> GetObservationCategoryById(Int32 id);
        Task<Response> GetObservationCategory_ObservationCategoryListProfile(Request request);
        Task<IEnumerable<ObservationCategoryReferenceResponse>> GetObservationCategoryReferencesAsync(Int32 observationcategoryId);
        Task<CreationResponseModel<Int32>>CreateObservationCategory(ObservationCategoryModel observationcategory);
        Task<CreationResponseModel<Int32>>UpdateObservationCategory(ObservationCategoryModel observationcategory);
        Task<bool>DeleteObservationCategory(Int32 id);
        Task<CreationResponseModel<Int32>>CreateObservationCategoryForm(ObservationCategoryModel observationcategory);
        Task<CreationResponseModel<Int32>>UpdateObservationCategoryForm(ObservationCategoryModel observationcategory);
    }
}
