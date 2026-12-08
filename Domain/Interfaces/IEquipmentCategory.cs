using System.Collections.Generic;
using Interfaces;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.EquipmentCategory;
using DTOs.EquipmentCategory;

namespace Interfaces
    {
    public interface IEquipmentCategory
    {
        Task<Response>GetEquipmentCategory(Request request);
        Task<List<EquipmentCategoryModel>> GetAllEquipmentCategory();
        Task<EquipmentCategoryModel?> GetEquipmentCategoryById(Int32 id);
        Task<Response> GetEquipmentCategory_EquipmentCategoryListProfile(Request request);
        Task<IEnumerable<EquipmentCategoryReferenceResponse>> GetEquipmentCategoryReferencesAsync(Int32 equipmentcategoryId);
        Task<CreationResponseModel<Int32>>CreateEquipmentCategory(EquipmentCategoryModel equipmentcategory);
        Task<CreationResponseModel<Int32>>UpdateEquipmentCategory(EquipmentCategoryModel equipmentcategory);
        Task<bool>DeleteEquipmentCategory(Int32 id);
        Task<CreationResponseModel<Int32>>CreateEquipmentCategoryForm(EquipmentCategoryModel equipmentcategory);
        Task<CreationResponseModel<Int32>>UpdateEquipmentCategoryForm(EquipmentCategoryModel equipmentcategory);
    }
}
