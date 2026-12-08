using Entities.Models.JourneyPlan;
using Entities.Models.RuleCriteria;

namespace BusinessRule.JourneyPlan
{
    public class JourneyPlanRule
    {
        public async Task<string> ValidateAllRule(JourneyPlanModel journeyplan, string formName)
        {
            var errors = new List<string>();

            return errors.Any() ? string.Join(", ", errors) : "Validation passed";
        }

        public async Task<List<ValidationModel>> ValidateTable_JourneyPlan(JourneyPlanModel journeyplan)
        {
            var failResponse = new List<ValidationModel>();
            return failResponse;
        }

        }
    }
