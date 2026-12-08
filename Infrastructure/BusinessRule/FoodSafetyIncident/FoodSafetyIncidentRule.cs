using Entities.Models.FoodSafetyIncident;
using Entities.Models.RuleCriteria;

namespace BusinessRule.FoodSafetyIncident
{
    public class FoodSafetyIncidentRule
    {
        public async Task<string> ValidateAllRule(FoodSafetyIncidentModel foodsafetyincident, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_FoodSafetyIncident(FoodSafetyIncidentModel foodsafetyincident)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
