using Entities.Models.ObservationCategory;
using Entities.Models.RuleCriteria;

namespace BusinessRule.ObservationCategory
{
    public class ObservationCategoryRule
    {
        public async Task<string> ValidateAllRule(ObservationCategoryModel observationcategory, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_ObservationCategory(ObservationCategoryModel observationcategory)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
