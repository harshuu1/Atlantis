using Entities.Models.IncidentCategory;
using Entities.Models.RuleCriteria;

namespace BusinessRule.IncidentCategory
{
    public class IncidentCategoryRule
    {
        public async Task<string> ValidateAllRule(IncidentCategoryModel incidentcategory, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_IncidentCategory(IncidentCategoryModel incidentcategory)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
