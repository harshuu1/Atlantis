using Entities.Models.JourneyVehicle;
using Entities.Models.RuleCriteria;

namespace BusinessRule.JourneyVehicle
{
    public class JourneyVehicleRule
    {
        public async Task<string> ValidateAllRule(JourneyVehicleModel journeyvehicle, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_JourneyVehicle(JourneyVehicleModel journeyvehicle)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
