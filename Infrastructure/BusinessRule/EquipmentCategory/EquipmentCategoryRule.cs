using Entities.Models.EquipmentCategory;
using Entities.Models.RuleCriteria;

namespace BusinessRule.EquipmentCategory
{
    public class EquipmentCategoryRule
    {
        public async Task<string> ValidateAllRule(EquipmentCategoryModel equipmentcategory, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_EquipmentCategory(EquipmentCategoryModel equipmentcategory)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
